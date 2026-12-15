using System.Text;
using System.Text.Json;
using Assignment3.ApiClients;
using Assignment3.Models;
using Assignment3.Repositories;
using Microsoft.Data.SqlClient;

namespace Assignment3.Services;

/// <summary>
/// Coordinates API ingestion, DTO validation, stored-procedure persistence, and reporting.
/// </summary>
public sealed class ReconciliationOrchestrator
{
    private static readonly JsonSerializerOptions PrettyJsonOptions = new() { WriteIndented = true };

    private readonly IMeterApiClient _apiClient;
    private readonly IMeterReconciliationRepository _repository;
    private readonly decimal _highVarianceThreshold;

    public ReconciliationOrchestrator(
        IMeterApiClient apiClient,
        IMeterReconciliationRepository repository,
        decimal highVarianceThreshold = 5000m)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _highVarianceThreshold = highVarianceThreshold;
    }

    public async Task<ReconciliationRunResult> RunMeterReconciliationAsync(
        string? feederId = null,
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        string? initialCursor = null,
        CancellationToken cancellationToken = default)
    {
        var result = new ReconciliationRunResult
        {
            RunId = Guid.NewGuid(),
            FeederId = feederId,
            BatchCursor = initialCursor,
            StartedAtUtc = DateTime.UtcNow
        };

        var errors = new List<string>();
        var visitedCursors = new HashSet<string>(StringComparer.Ordinal);
        string? currentCursor = initialCursor;

        try
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(currentCursor) && !visitedCursors.Add(currentCursor))
                {
                    errors.Add($"Pagination aborted: duplicate cursor '{currentCursor}' returned by API.");
                    break;
                }

                MeterReadingBatchResponse batch = await _apiClient.GetMeterReadingsBatchAsync(
                    feederId, fromUtc, toUtc, currentCursor, cancellationToken);

                result.BatchCursor = batch.BatchCursor ?? currentCursor ?? result.BatchCursor;

                if (batch.Readings.Count == 0)
                    break;

                result.TotalFetched += batch.Readings.Count;

                foreach (MeterReadingDto reading in batch.Readings)
                {
                    await ProcessSingleReadingAsync(reading, result, errors, cancellationToken);
                }

                if (!batch.HasMore || string.IsNullOrWhiteSpace(batch.NextCursor))
                    break;

                currentCursor = batch.NextCursor;
            }

            result.RunStatus = DetermineRunStatus(result, apiFetchFailed: false);
        }
        catch (ApiClientException ex)
        {
            string msg = $"API failure (HTTP {(int?)ex.StatusCode}): {ex.Message}";
            Console.WriteLine($"[ERROR] {msg}");
            errors.Add(msg);
            result.RunStatus = result.TotalFetched == 0 ? "FAILED" : "PARTIAL_SUCCESS";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            string msg = $"Unexpected reconciliation error: {ex.Message}";
            Console.WriteLine($"[ERROR] {msg}");
            errors.Add(msg);
            result.RunStatus = result.TotalFetched == 0 ? "FAILED" : "PARTIAL_SUCCESS";
        }
        finally
        {
            result.CompletedAtUtc = DateTime.UtcNow;
            if (errors.Count > 0)
                result.ErrorMessage = string.Join(" | ", errors.Take(10));

            await PersistRunSummarySafelyAsync(result, cancellationToken);
        }

        return result;
    }

    public async Task<SyncSummary> SyncTariffSlabsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TariffSlabDto> slabs = await _apiClient.GetTariffUpdatesAsync(cancellationToken);
        int inserted = 0, updated = 0, failed = 0;
        var details = new List<string>();

        foreach (TariffSlabDto slab in slabs)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(slab.SlabCode) || slab.MinUnits < 0 || slab.RatePerUnit < 0)
                {
                    Console.WriteLine($"[WARN] Skipping invalid tariff slab '{slab.SlabCode}'.");
                    details.Add($"{slab.SlabCode} | {slab.ConsumerCategory} | INVALID_SKIPPED");
                    failed++;
                    continue;
                }

                UpsertActionResult<int> outcome = await _repository.UpsertTariffSlabAsync(slab, cancellationToken);
                if (string.Equals(outcome.ActionTaken, "INSERT", StringComparison.OrdinalIgnoreCase))
                    inserted++;
                else
                    updated++;

                details.Add($"{slab.SlabCode} | {slab.ConsumerCategory} | Rate: {slab.RatePerUnit:F2} | {outcome.ActionTaken} (Id={outcome.Id})");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[SQL ERROR #{ex.Number}] Failed tariff slab '{slab.SlabCode}': {ex.Message}");
                details.Add($"{slab.SlabCode} | SQL_ERROR #{ex.Number}");
                failed++;
            }
        }

        return new SyncSummary(slabs.Count, inserted, updated, failed, details);
    }

    public async Task<SyncSummary> SyncDispatchAlertsAsync(
        string? feederId = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DispatchAlertDto> alerts = await _apiClient.GetDispatchAlertsAsync(feederId, cancellationToken);
        int inserted = 0, updated = 0, failed = 0;
        var details = new List<string>();

        foreach (DispatchAlertDto alert in alerts)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(alert.ExternalTicketId) || string.IsNullOrWhiteSpace(alert.FeederId))
                {
                    Console.WriteLine($"[WARN] Skipping invalid dispatch alert '{alert.ExternalTicketId}'.");
                    details.Add($"{alert.ExternalTicketId} | INVALID_SKIPPED");
                    failed++;
                    continue;
                }

                UpsertActionResult<long> outcome = await _repository.UpsertDispatchAlertAsync(alert, cancellationToken);
                if (string.Equals(outcome.ActionTaken, "INSERT", StringComparison.OrdinalIgnoreCase))
                    inserted++;
                else
                    updated++;

                details.Add($"{alert.ExternalTicketId} | {alert.FeederId} | {alert.AlertType} ({alert.Severity}) | {outcome.ActionTaken} (Id={outcome.Id})");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[SQL ERROR #{ex.Number}] Failed dispatch alert '{alert.ExternalTicketId}': {ex.Message}");
                details.Add($"{alert.ExternalTicketId} | SQL_ERROR #{ex.Number}");
                failed++;
            }
        }

        return new SyncSummary(alerts.Count, inserted, updated, failed, details);
    }

    public Task<MeterReadingDto> SubmitMeterReadingToApiAsync(
        MeterReadingDto reading,
        CancellationToken cancellationToken = default) =>
        _apiClient.PostMeterReadingAsync(reading, cancellationToken);

    public Task<TariffSlabDto> SubmitTariffSlabToApiAsync(
        TariffSlabDto slab,
        CancellationToken cancellationToken = default) =>
        _apiClient.PostTariffSlabAsync(slab, cancellationToken);

    public Task<DispatchAlertDto> SubmitDispatchAlertToApiAsync(
        DispatchAlertDto alert,
        CancellationToken cancellationToken = default) =>
        _apiClient.PostDispatchAlertAsync(alert, cancellationToken);

    public Task<IReadOnlyList<AnomalousReadingRecord>> GetAnomalousReadingsAsync(
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        string? anomalyType = null,
        decimal? minAbsVariance = null,
        CancellationToken cancellationToken = default) =>
        _repository.GetAnomalousReadingsAsync(fromUtc, toUtc, anomalyType, minAbsVariance, cancellationToken);

    public Task<IReadOnlyList<ReconciliationSummaryRecord>> GetReconciliationSummaryAsync(
        Guid? runId = null,
        string? feederId = null,
        int topN = 20,
        CancellationToken cancellationToken = default) =>
        _repository.GetReconciliationSummaryAsync(runId, feederId, topN, cancellationToken);

    public async Task<string> ExportAnomaliesReportAsync(
        string filePath,
        string? anomalyType = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<AnomalousReadingRecord> rows = await _repository.GetAnomalousReadingsAsync(
            anomalyType: anomalyType, cancellationToken: cancellationToken);

        return await WriteReportFileAsync(filePath, rows, BuildAnomaliesCsv, cancellationToken);
    }

    public async Task<string> ExportSummariesReportAsync(
        string filePath,
        int topN = 50,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ReconciliationSummaryRecord> rows = await _repository.GetReconciliationSummaryAsync(
            topN: topN, cancellationToken: cancellationToken);

        return await WriteReportFileAsync(filePath, rows, BuildSummariesCsv, cancellationToken);
    }

    private async Task ProcessSingleReadingAsync(
        MeterReadingDto reading,
        ReconciliationRunResult result,
        List<string> errors,
        CancellationToken cancellationToken)
    {
        string? validationError = ValidateReadingDto(reading);
        if (validationError is not null)
        {
            await LogMalformedReadingSafelyAsync(result, reading, validationError, errors, cancellationToken);
            return;
        }

        try
        {
            reading.BatchCursor ??= result.BatchCursor;

            ReadingIngestionOutcome outcome = await _repository.IngestReadingWithDeltaAsync(
                result.RunId, reading, _highVarianceThreshold, cancellationToken);

            result.ProcessedDetails.Add(new ProcessedReadingDetail(
                reading.ExternalReadingId,
                reading.MeterSerial,
                reading.CurrentValue,
                outcome.ProcessStatus,
                outcome.ConsumptionDelta,
                outcome.BilledAmount,
                outcome.IsAnomalous));

            switch (outcome.ProcessStatus.ToUpperInvariant())
            {
                case "INSERTED":
                    result.InsertedCount++;
                    if (outcome.IsAnomalous)
                        result.AnomalyCount++;
                    break;

                case "DUPLICATE":
                    result.DuplicateCount++;
                    break;

                case "UNKNOWN_METER":
                case "ANOMALOUS":
                    result.AnomalyCount++;
                    break;

                default:
                    result.FailedCount++;
                    errors.Add($"Unhandled status '{outcome.ProcessStatus}' for reading '{reading.ExternalReadingId}'.");
                    break;
            }
        }
        catch (SqlException ex)
        {
            string msg = $"SQL Error #{ex.Number} (Proc: {ex.Procedure}) on reading '{reading.ExternalReadingId}': {ex.Message}";
            Console.WriteLine($"[SQL ERROR] {msg}");
            errors.Add(msg);
            result.FailedCount++;
            result.ProcessedDetails.Add(new ProcessedReadingDetail(
                reading.ExternalReadingId, reading.MeterSerial, reading.CurrentValue, $"SQL_ERR_{ex.Number}", null, null, false));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            string msg = $"Error processing reading '{reading.ExternalReadingId}': {ex.Message}";
            Console.WriteLine($"[ERROR] {msg}");
            errors.Add(msg);
            result.FailedCount++;
            result.ProcessedDetails.Add(new ProcessedReadingDetail(
                reading.ExternalReadingId, reading.MeterSerial, reading.CurrentValue, "FAILED", null, null, false));
        }
    }

    private async Task LogMalformedReadingSafelyAsync(
        ReconciliationRunResult result,
        MeterReadingDto reading,
        string validationError,
        List<string> errors,
        CancellationToken cancellationToken)
    {
        try
        {
            string safeSerial = string.IsNullOrWhiteSpace(reading.MeterSerial) ? "UNKNOWN_SERIAL" : reading.MeterSerial;
            await _repository.LogAnomalyReadingAsync(
                result.RunId,
                reading.ExternalReadingId,
                safeSerial,
                reading.ReadingTimestampUtc == default ? null : reading.ReadingTimestampUtc,
                previousValue: null,
                reportedValue: reading.CurrentValue,
                varianceDelta: null,
                anomalyType: "MALFORMED_PAYLOAD",
                reason: validationError,
                rawPayload: reading.RawPayload ?? JsonSerializer.Serialize(reading),
                cancellationToken: cancellationToken);

            result.AnomalyCount++;
            result.ProcessedDetails.Add(new ProcessedReadingDetail(
                reading.ExternalReadingId, safeSerial, reading.CurrentValue, "MALFORMED_PAYLOAD", null, null, true));
        }
        catch (SqlException ex)
        {
            string msg = $"SQL Error #{ex.Number} logging malformed reading '{reading.ExternalReadingId}': {ex.Message}";
            Console.WriteLine($"[SQL ERROR] {msg}");
            errors.Add(msg);
            result.FailedCount++;
        }
    }

    private async Task PersistRunSummarySafelyAsync(ReconciliationRunResult result, CancellationToken cancellationToken)
    {
        try
        {
            await _repository.LogReconciliationRunAsync(result, cancellationToken);
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"[SQL ERROR #{ex.Number}] Failed to persist ReconciliationAuditLog: {ex.Message}");
        }
    }

    private static string? ValidateReadingDto(MeterReadingDto reading)
    {
        if (string.IsNullOrWhiteSpace(reading.ExternalReadingId))
            return "ExternalReadingId is missing or empty.";

        if (string.IsNullOrWhiteSpace(reading.MeterSerial))
            return $"MeterSerial is missing for ExternalReadingId '{reading.ExternalReadingId}'.";

        if (reading.ReadingTimestampUtc == default)
            return $"ReadingTimestampUtc is invalid or missing for '{reading.ExternalReadingId}'.";

        return null;
    }

    private static string DetermineRunStatus(ReconciliationRunResult result, bool apiFetchFailed)
    {
        if (apiFetchFailed)
            return "FAILED";

        return (result.FailedCount > 0 || result.AnomalyCount > 0)
            ? "PARTIAL_SUCCESS"
            : "SUCCESS";
    }

    private static async Task<string> WriteReportFileAsync<T>(
        string filePath,
        IReadOnlyList<T> rows,
        Func<IReadOnlyList<T>, string> csvBuilder,
        CancellationToken cancellationToken)
    {
        string fullPath = Path.GetFullPath(filePath);
        string? dir = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        bool isJson = fullPath.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
        string content = isJson
            ? JsonSerializer.Serialize(rows, PrettyJsonOptions)
            : csvBuilder(rows);

        await File.WriteAllTextAsync(fullPath, content, Encoding.UTF8, cancellationToken);
        return fullPath;
    }

    private static string BuildAnomaliesCsv(IReadOnlyList<AnomalousReadingRecord> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("AnomalyId,RunId,ExternalReadingId,MeterSerial,FeederId,AccountNumber,ConsumerName,ReadingTimestampUtc,PreviousValue,ReportedValue,VarianceDelta,AnomalyType,Reason,LoggedAtUtc");

        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(",",
                r.AnomalyId,
                CsvEscape(r.RunId?.ToString()),
                CsvEscape(r.ExternalReadingId),
                CsvEscape(r.MeterSerial),
                CsvEscape(r.FeederId),
                CsvEscape(r.AccountNumber),
                CsvEscape(r.ConsumerName),
                CsvEscape(r.ReadingTimestampUtc?.ToString("O")),
                r.PreviousValue?.ToString("F4") ?? "",
                r.ReportedValue?.ToString("F4") ?? "",
                r.VarianceDelta?.ToString("F4") ?? "",
                CsvEscape(r.AnomalyType),
                CsvEscape(r.Reason),
                CsvEscape(r.LoggedAtUtc.ToString("O"))));
        }

        return sb.ToString();
    }

    private static string BuildSummariesCsv(IReadOnlyList<ReconciliationSummaryRecord> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("AuditId,RunId,FeederId,BatchCursor,StartedAtUtc,CompletedAtUtc,TotalFetched,InsertedCount,DuplicateCount,AnomalyCount,FailedCount,RunStatus,ErrorMessage");

        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(",",
                r.AuditId,
                r.RunId,
                CsvEscape(r.FeederId),
                CsvEscape(r.BatchCursor),
                CsvEscape(r.StartedAtUtc.ToString("O")),
                CsvEscape(r.CompletedAtUtc.ToString("O")),
                r.TotalFetched,
                r.InsertedCount,
                r.DuplicateCount,
                r.AnomalyCount,
                r.FailedCount,
                CsvEscape(r.RunStatus),
                CsvEscape(r.ErrorMessage)));
        }

        return sb.ToString();
    }

    private static string CsvEscape(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return $"\"{value.Replace("\"", "\"\"")}\"";

        return value;
    }
}

public sealed record SyncSummary(
    int TotalFetched,
    int Inserted,
    int Updated,
    int Failed,
    IReadOnlyList<string> ItemDetails);
