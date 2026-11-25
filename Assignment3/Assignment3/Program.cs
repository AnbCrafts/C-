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
            Console.WriteLine($"Tariff Sync -> Fetched: {summary.TotalFetched}, Inserted: {summary.Inserted}, Updated: {summary.Updated}, Failed: {summary.Failed}");
            return summary.Failed > 0 ? 1 : 0;
        }

        if (HasFlag(args, "--alerts"))
        {
            string? feeder = GetArgValue(args, "--feeder");
            SyncSummary summary = await orchestrator.SyncDispatchAlertsAsync(feeder, ct);
            Console.WriteLine($"Dispatch Alerts Sync -> Fetched: {summary.TotalFetched}, Inserted: {summary.Inserted}, Updated: {summary.Updated}, Failed: {summary.Failed}");
            return summary.Failed > 0 ? 1 : 0;
        }

        if (HasFlag(args, "--anomalies"))
        {
            string? type = GetArgValue(args, "--type");
            var rows = await orchestrator.GetAnomalousReadingsAsync(anomalyType: type, cancellationToken: ct);
            PrintAnomalies(rows);
            return 0;
        }

        if (HasFlag(args, "--summaries"))
        {
            string? feeder = GetArgValue(args, "--feeder");
            int top = int.TryParse(GetArgValue(args, "--top"), out int n) && n > 0 ? n : 20;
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
            Console.WriteLine("1. Run Meter Readings Reconciliation Sync");
            Console.WriteLine("2. Sync Tariff Slab Updates");
            Console.WriteLine("3. Sync Outage / Dispatch Alerts");
            Console.WriteLine("4. View Batch Reconciliation Summaries");
            Console.WriteLine("5. Query Anomalous / High-Variance Readings");
            Console.WriteLine("6. Export Report (CSV or JSON)");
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
                        Console.WriteLine($"Tariff Sync -> Fetched: {tariffSummary.TotalFetched}, Inserted: {tariffSummary.Inserted}, Updated: {tariffSummary.Updated}, Failed: {tariffSummary.Failed}");
                        break;
                    case "3":
                        Console.Write("Filter by Feeder ID (leave blank for all): ");
                        string? alertFeeder = NullIfEmpty(Console.ReadLine());
                        var alertSummary = await orchestrator.SyncDispatchAlertsAsync(alertFeeder, ct);
                        Console.WriteLine($"Dispatch Alerts Sync -> Fetched: {alertSummary.TotalFetched}, Inserted: {alertSummary.Inserted}, Updated: {alertSummary.Updated}, Failed: {alertSummary.Failed}");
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
                    case "0":
                        Console.WriteLine("Exiting.");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 0-6.");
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

        var rows = await orchestrator.GetReconciliationSummaryAsync(feederId: feeder, topN: topN, cancellationToken: ct);
        PrintSummaries(rows);
    }

    private static async Task HandleInteractiveAnomaliesAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        Console.Write("Anomaly Type filter (UNKNOWN_METER, NEGATIVE_DELTA, HIGH_VARIANCE, MALFORMED_PAYLOAD, or blank): ");
        string? type = NullIfEmpty(Console.ReadLine());

        Console.Write("Minimum Absolute Variance kWh (optional): ");
        decimal? minVar = decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d) ? d : null;

        var rows = await orchestrator.GetAnomalousReadingsAsync(anomalyType: type, minAbsVariance: minVar, cancellationToken: ct);
        PrintAnomalies(rows);
    }

    private static async Task HandleInteractiveExportAsync(ReconciliationOrchestrator orchestrator, CancellationToken ct)
    {
        Console.Write("Report type ([1] Anomalies, [2] Summaries): ");
        string? kind = Console.ReadLine()?.Trim();

        Console.Write("Output file path (.csv or .json, e.g. report.csv): ");
        string? path = NullIfEmpty(Console.ReadLine()) ?? $"report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";

        string written = kind == "2"
            ? await orchestrator.ExportSummariesReportAsync(path, cancellationToken: ct)
            : await orchestrator.ExportAnomaliesReportAsync(path, cancellationToken: ct);

        Console.WriteLine($"Report written successfully to: {written}");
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
