using System.Globalization;
using Assignment3.ApiClients;
using Assignment3.Configuration;
using Assignment3.Models;
using Assignment3.Repositories;
using Assignment3.Services;
using Microsoft.Data.SqlClient;

namespace Assignment3;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        try
        {
            AppSettings settings = AppSettings.Load(AppContext.BaseDirectory);

            using var httpClient = new HttpClient();
            IMeterApiClient apiClient = new MeterApiClient(httpClient, settings.ApiSettings);
            IMeterReconciliationRepository repository = new MeterReconciliationRepository(
                settings.ConnectionStrings.DefaultConnection,
                settings.ReconciliationSettings.SqlCommandTimeoutSeconds);

            var orchestrator = new ReconciliationOrchestrator(
                apiClient,
                repository,
                settings.ReconciliationSettings.HighVarianceThreshold);

            if (args.Length > 0)
                return await RunCliAsync(args, orchestrator, cts.Token);

            await RunInteractiveMenuAsync(orchestrator, cts.Token);
            return 0;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nOperation cancelled by user.");
            return 2;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Fatal error: {ex.Message}");
            Console.ResetColor();
            return 1;
        }
    }

    private static async Task<int> RunCliAsync(
        string[] args,
        ReconciliationOrchestrator orchestrator,
        CancellationToken ct)
    {
        if (HasFlag(args, "--help") || HasFlag(args, "-h"))
        {
            PrintCliHelp();
            return 0;
        }

        if (HasFlag(args, "--sync"))
        {
            string? feeder = GetArgValue(args, "--feeder");
            DateTime? from = ParseDateOrNull(GetArgValue(args, "--from"));
            DateTime? to = ParseDateOrNull(GetArgValue(args, "--to"));
            string? cursor = GetArgValue(args, "--cursor");

            ReconciliationRunResult result = await orchestrator.RunMeterReconciliationAsync(feeder, from, to, cursor, ct);
            PrintRunResult(result);
            return result.RunStatus == "FAILED" ? 1 : 0;
        }

        if (HasFlag(args, "--tariffs"))
        {
            SyncSummary summary = await orchestrator.SyncTariffSlabsAsync(ct);
            PrintSyncSummary("Tariff Sync", summary);
            return summary.Failed > 0 ? 1 : 0;
        }

        if (HasFlag(args, "--alerts"))
        {
            string? feeder = GetArgValue(args, "--feeder");
            SyncSummary summary = await orchestrator.SyncDispatchAlertsAsync(feeder, ct);
            PrintSyncSummary("Dispatch Alerts Sync", summary);
            return summary.Failed > 0 ? 1 : 0;
        }

        if (HasFlag(args, "--anomalies"))
        {
            string? type = GetArgValue(args, "--type");
            Console.WriteLine("[API CALL] None — Direct SQL Stored Procedure: Assignment3.usp_GetAnomalousReadings");
            var rows = await orchestrator.GetAnomalousReadingsAsync(anomalyType: type, cancellationToken: ct);
            PrintAnomalies(rows);
            return 0;
        }

        if (HasFlag(args, "--summaries"))
        {
            string? feeder = GetArgValue(args, "--feeder");
            int top = int.TryParse(GetArgValue(args, "--top"), out int n) && n > 0 ? n : 20;
            Console.WriteLine("[API CALL] None — Direct SQL Stored Procedure: Assignment3.usp_GetReconciliationSummary");
            var rows = await orchestrator.GetReconciliationSummaryAsync(feederId: feeder, topN: top, cancellationToken: ct);
            PrintSummaries(rows);
            return 0;
        }

        if (HasFlag(args, "--export"))
        {
            string path = GetArgValue(args, "--export") ?? $"report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";
            string kind = GetArgValue(args, "--report") ?? "anomalies";

            string written = string.Equals(kind, "summaries", StringComparison.OrdinalIgnoreCase)
                ? await orchestrator.ExportSummariesReportAsync(path, cancellationToken: ct)
                : await orchestrator.ExportAnomaliesReportAsync(path, cancellationToken: ct);

            Console.WriteLine($"Exported {kind} report to: {written}");
            return 0;
        }

        Console.WriteLine("Unrecognized CLI options.");
        PrintCliHelp();
        return 1;
    }

    private static async Task RunInteractiveMenuAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            Console.WriteLine();
            Console.WriteLine("============================================================");
            Console.WriteLine("   Utility Meter Reconciliation Console (Assignment3)");
            Console.WriteLine("============================================================");
            Console.WriteLine("1. Run Meter Readings Reconciliation Sync (GET -> Upsert/Bill)");
            Console.WriteLine("2. Sync Tariff Slab Updates               (GET -> Merge)");
            Console.WriteLine("3. Sync Outage / Dispatch Alerts          (GET -> Merge)");
            Console.WriteLine("4. View Batch Reconciliation Summaries    (SQL SP Select)");
            Console.WriteLine("5. Query Anomalous / High-Variance Rows   (SQL SP Select)");
            Console.WriteLine("6. Export Report (CSV or JSON)            (SQL SP -> File)");
            Console.WriteLine("7. Submit New Data to Web API             (POST new records)");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await HandleInteractiveSyncAsync(orchestrator, ct);
                        break;
                    case "2":
                        var tariffSummary = await orchestrator.SyncTariffSlabsAsync(ct);
                        PrintSyncSummary("Tariff Sync (SP: Assignment3.usp_UpsertTariffSlab)", tariffSummary);
                        break;
                    case "3":
                        Console.Write("Filter by Feeder ID (leave blank for all): ");
                        string? alertFeeder = NullIfEmpty(Console.ReadLine());
                        var alertSummary = await orchestrator.SyncDispatchAlertsAsync(alertFeeder, ct);
                        PrintSyncSummary("Dispatch Alerts Sync (SP: Assignment3.usp_UpsertDispatchAlert)", alertSummary);
                        break;
                    case "4":
                        await HandleInteractiveSummariesAsync(orchestrator, ct);
                        break;
                    case "5":
                        await HandleInteractiveAnomaliesAsync(orchestrator, ct);
                        break;
                    case "6":
                        await HandleInteractiveExportAsync(orchestrator, ct);
                        break;
                    case "7":
                        await HandleInteractivePostDataAsync(orchestrator, ct);
                        break;
                    case "0":
                        Console.WriteLine("Exiting.");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 0-7.");
                        break;
                }
            }
            catch (ApiClientException ex)
            {
                Console.WriteLine($"[API ERROR] HTTP {(int?)ex.StatusCode}: {ex.Message}");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[SQL ERROR #{ex.Number}] {ex.Message}");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }

    private static async Task HandleInteractiveSyncAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        Console.Write("Feeder ID (optional, e.g. FDR-01): ");
        string? feeder = NullIfEmpty(Console.ReadLine());

        Console.Write("From UTC (optional, yyyy-MM-dd): ");
        DateTime? from = ParseDateOrNull(Console.ReadLine());

        Console.Write("To UTC (optional, yyyy-MM-dd): ");
        DateTime? to = ParseDateOrNull(Console.ReadLine());

        Console.Write("Start Cursor (optional): ");
        string? cursor = NullIfEmpty(Console.ReadLine());

        ReconciliationRunResult result = await orchestrator.RunMeterReconciliationAsync(feeder, from, to, cursor, ct);
        PrintRunResult(result);
    }

    private static async Task HandleInteractiveSummariesAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        Console.Write("Filter by Feeder ID (optional): ");
        string? feeder = NullIfEmpty(Console.ReadLine());

        Console.Write("Max rows to display (default 10): ");
        int topN = int.TryParse(Console.ReadLine(), out int parsed) && parsed > 0 ? parsed : 10;

        Console.WriteLine("[API CALL] None — Direct SQL Stored Procedure: Assignment3.usp_GetReconciliationSummary");
        var rows = await orchestrator.GetReconciliationSummaryAsync(feederId: feeder, topN: topN, cancellationToken: ct);
        PrintSummaries(rows);
    }

    private static async Task HandleInteractiveAnomaliesAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        Console.Write("Anomaly Type filter (UNKNOWN_METER, NEGATIVE_DELTA, HIGH_VARIANCE, MALFORMED_PAYLOAD, or blank): ");
        string? type = NullIfEmpty(Console.ReadLine());

        Console.Write("Minimum Absolute Variance kWh (optional): ");
        decimal? minVar = decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d) ? d : null;

        Console.WriteLine("[API CALL] None — Direct SQL Stored Procedure: Assignment3.usp_GetAnomalousReadings");
        var rows = await orchestrator.GetAnomalousReadingsAsync(anomalyType: type, minAbsVariance: minVar, cancellationToken: ct);
        PrintAnomalies(rows);
    }

    private static async Task HandleInteractiveExportAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        Console.Write("Report type ([1] Anomalies, [2] Summaries): ");
        string? kind = Console.ReadLine()?.Trim();

        Console.Write("Output file path (.csv or .json, e.g. report.csv): ");
        string? path = NullIfEmpty(Console.ReadLine()) ?? $"report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";

        string procName = kind == "2" ? "Assignment3.usp_GetReconciliationSummary" : "Assignment3.usp_GetAnomalousReadings";
        Console.WriteLine($"[API CALL] None — Direct SQL Stored Procedure: {procName}");

        string written = kind == "2"
            ? await orchestrator.ExportSummariesReportAsync(path, cancellationToken: ct)
            : await orchestrator.ExportAnomaliesReportAsync(path, cancellationToken: ct);

        Console.WriteLine($"Report written successfully to: {written}");
    }

    private static async Task HandleInteractivePostDataAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        Console.WriteLine("Submit new data into Web API (so the next Sync Option 1/2/3 picks it up):");
        Console.WriteLine("  [1] New Meter Reading  (POST /api/v1/meter-readings)");
        Console.WriteLine("  [2] New Tariff Slab    (POST /api/v1/tariff-updates)");
        Console.WriteLine("  [3] New Dispatch Alert (POST /api/v1/dispatch-alerts)");
        Console.Write("Choose type: ");
        string? subChoice = Console.ReadLine()?.Trim();

        switch (subChoice)
        {
            case "1":
            {
                string defaultId = $"EXT-RD-{DateTime.UtcNow:HHmmss}";
                Console.Write($"External Reading ID (default {defaultId}): ");
                string extId = NullIfEmpty(Console.ReadLine()) ?? defaultId;

                Console.Write("Meter Serial (default MTR-9001): ");
                string serial = NullIfEmpty(Console.ReadLine()) ?? "MTR-9001";

                Console.Write("Feeder ID (default FDR-01): ");
                string feeder = NullIfEmpty(Console.ReadLine()) ?? "FDR-01";

                Console.Write("Current Meter Value kWh (e.g. 1650.50): ");
                decimal value = decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v) ? v : 1650.50m;

                var dto = new MeterReadingDto
                {
                    ExternalReadingId = extId,
                    MeterSerial = serial,
                    FeederId = feeder,
                    BatchCursor = "CUR-MANUAL",
                    ReadingTimestampUtc = DateTime.UtcNow,
                    CurrentValue = value
                };

                var created = await orchestrator.SubmitMeterReadingToApiAsync(dto, ct);
                Console.WriteLine($"Queued in API: {created.ExternalReadingId} | {created.MeterSerial} | {created.CurrentValue:F2} kWh. Now run Option 1 to sync into SQL Server!");
                break;
            }
            case "2":
            {
                string defaultCode = $"RES-T-{DateTime.UtcNow:HHmm}";
                Console.Write($"Slab Code (default {defaultCode}): ");
                string code = NullIfEmpty(Console.ReadLine()) ?? defaultCode;

                Console.Write("Consumer Category (RESIDENTIAL / COMMERCIAL, default RESIDENTIAL): ");
                string cat = NullIfEmpty(Console.ReadLine()) ?? "RESIDENTIAL";

                Console.Write("Min Units (default 500): ");
                decimal minU = decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal m1) ? m1 : 500m;

                Console.Write("Rate Per Unit (default 9.50): ");
                decimal rate = decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal r) ? r : 9.50m;

                var slab = new TariffSlabDto
                {
                    SlabCode = code,
                    ConsumerCategory = cat,
                    MinUnits = minU,
                    MaxUnits = null,
                    RatePerUnit = rate,
                    FixedCharge = 125.00m,
                    EffectiveFrom = DateTime.UtcNow.Date,
                    IsActive = true
                };

                var created = await orchestrator.SubmitTariffSlabToApiAsync(slab, ct);
                Console.WriteLine($"Queued in API: {created.SlabCode} ({created.ConsumerCategory}) @ {created.RatePerUnit:F2}. Now run Option 2 to sync into SQL Server!");
                break;
            }
            case "3":
            {
                string defaultTicket = $"TKT-{DateTime.UtcNow:HHmmss}";
                Console.Write($"External Ticket ID (default {defaultTicket}): ");
                string ticketId = NullIfEmpty(Console.ReadLine()) ?? defaultTicket;

                Console.Write("Feeder ID (default FDR-01): ");
                string feeder = NullIfEmpty(Console.ReadLine()) ?? "FDR-01";

                Console.Write("Meter Serial (optional, e.g. MTR-9001): ");
                string? serial = NullIfEmpty(Console.ReadLine());

                Console.Write("Alert Type (OUTAGE / TAMPER / VOLTAGE_DROP, default OUTAGE): ");
                string alertType = NullIfEmpty(Console.ReadLine()) ?? "OUTAGE";

                Console.Write("Severity (LOW / MEDIUM / HIGH / CRITICAL, default HIGH): ");
                string severity = NullIfEmpty(Console.ReadLine()) ?? "HIGH";

                var alert = new DispatchAlertDto
                {
                    ExternalTicketId = ticketId,
                    FeederId = feeder,
                    MeterSerial = serial,
                    AlertType = alertType,
                    Severity = severity,
                    Description = $"Submitted manually from console at {DateTime.UtcNow:u}",
                    Status = "OPEN",
                    ReportedAtUtc = DateTime.UtcNow
                };

                var created = await orchestrator.SubmitDispatchAlertToApiAsync(alert, ct);
                Console.WriteLine($"Queued in API: {created.ExternalTicketId} | {created.FeederId} | {created.AlertType} ({created.Severity}). Now run Option 3 to sync into SQL Server!");
                break;
            }
            default:
                Console.WriteLine("Invalid selection. Enter 1, 2, or 3.");
                break;
        }
    }

    private static void PrintRunResult(ReconciliationRunResult r)
    {
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine($"Run ID          : {r.RunId}");
        Console.WriteLine($"Audit Log ID    : {r.AuditId?.ToString() ?? "N/A"}");
        Console.WriteLine($"Status          : {r.RunStatus}");
        Console.WriteLine($"Feeder / Cursor : {r.FeederId ?? "ALL"} / {r.BatchCursor ?? "N/A"}");
        Console.WriteLine($"Total Fetched   : {r.TotalFetched}");
        Console.WriteLine($"Inserted        : {r.InsertedCount}");
        Console.WriteLine($"Duplicates      : {r.DuplicateCount}");
        Console.WriteLine($"Anomalies       : {r.AnomalyCount}");
        Console.WriteLine($"Failed          : {r.FailedCount}");
        if (!string.IsNullOrWhiteSpace(r.ErrorMessage))
            Console.WriteLine($"Errors          : {r.ErrorMessage}");
        Console.WriteLine("------------------------------------------------------------");

        if (r.ProcessedDetails.Count > 0)
        {
            Console.WriteLine($"{"ExternalId",-18} {"Serial",-15} {"Value",10} {"Outcome",-16} {"Delta",10} {"Billed",10}");
            Console.WriteLine(new string('-', 84));
            foreach (var d in r.ProcessedDetails)
            {
                string outcome = d.IsAnomalous && d.OutcomeStatus == "INSERTED" ? "INSERTED(ANOM)" : d.OutcomeStatus;
                Console.WriteLine(
                    $"{d.ExternalReadingId,-18} {d.MeterSerial,-15} {d.CurrentValue,10:F2} {outcome,-16} {(d.ConsumptionDelta?.ToString("F2") ?? "-"),10} {(d.BilledAmount?.ToString("F2") ?? "-"),10}");
            }
        }
    }

    private static void PrintSyncSummary(string title, SyncSummary summary)
    {
        Console.WriteLine($"{title} -> Fetched: {summary.TotalFetched}, Inserted: {summary.Inserted}, Updated: {summary.Updated}, Failed: {summary.Failed}");
        foreach (string line in summary.ItemDetails)
        {
            Console.WriteLine($"  • {line}");
        }
    }

    private static void PrintSummaries(IReadOnlyList<ReconciliationSummaryRecord> rows)
    {
        if (rows.Count == 0)
        {
            Console.WriteLine("No reconciliation runs found.");
            return;
        }

        Console.WriteLine($"{"AuditId",-8} {"Status",-16} {"Feeder",-8} {"Fetched",7} {"Ins",5} {"Dup",5} {"Anom",5} {"Fail",5} {"CompletedUtc",-20}");
        Console.WriteLine(new string('-', 88));
        foreach (var r in rows)
        {
            Console.WriteLine(
                $"{r.AuditId,-8} {r.RunStatus,-16} {r.FeederId ?? "ALL",-8} {r.TotalFetched,7} {r.InsertedCount,5} {r.DuplicateCount,5} {r.AnomalyCount,5} {r.FailedCount,5} {r.CompletedAtUtc:yyyy-MM-dd HH:mm:ss}");
        }
    }

    private static void PrintAnomalies(IReadOnlyList<AnomalousReadingRecord> rows)
    {
        if (rows.Count == 0)
        {
            Console.WriteLine("No anomalous readings found.");
            return;
        }

        Console.WriteLine($"{"Id",-6} {"Serial",-15} {"Type",-18} {"Prev",10} {"Reported",10} {"Delta",10} {"Reason"}");
        Console.WriteLine(new string('-', 95));
        foreach (var r in rows)
        {
            Console.WriteLine(
                $"{r.AnomalyId,-6} {r.MeterSerial,-15} {r.AnomalyType,-18} {(r.PreviousValue?.ToString("F2") ?? "-"),10} {(r.ReportedValue?.ToString("F2") ?? "-"),10} {(r.VarianceDelta?.ToString("F2") ?? "-"),10} {r.Reason}");
        }
    }

    private static void PrintCliHelp()
    {
        Console.WriteLine("Usage: Assignment3 [options]");
        Console.WriteLine("  --sync [--feeder FDR-01] [--from yyyy-MM-dd] [--to yyyy-MM-dd] [--cursor CUR]");
        Console.WriteLine("  --tariffs");
        Console.WriteLine("  --alerts [--feeder FDR-01]");
        Console.WriteLine("  --anomalies [--type ANOMALY_TYPE]");
        Console.WriteLine("  --summaries [--feeder FDR-01] [--top 20]");
        Console.WriteLine("  --export <path.csv|json> [--report anomalies|summaries]");
    }

    private static bool HasFlag(string[] args, string flag) =>
        args.Any(a => string.Equals(a, flag, StringComparison.OrdinalIgnoreCase));

    private static string? GetArgValue(string[] args, string key)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], key, StringComparison.OrdinalIgnoreCase))
                return NullIfEmpty(args[i + 1]);
        }
        return null;
    }

    private static DateTime? ParseDateOrNull(string? input) =>
        DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out DateTime dt)
            ? dt
            : null;

    private static string? NullIfEmpty(string? input) =>
        string.IsNullOrWhiteSpace(input) ? null : input.Trim();
}
