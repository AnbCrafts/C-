namespace Assignment3.Models;

/// <summary>
/// Summarizes the outcome of a single reconciliation sync execution.
/// </summary>
public sealed class ReconciliationRunResult
{
    public Guid RunId { get; set; } = Guid.NewGuid();
    public long? AuditId { get; set; }
    public string? FeederId { get; set; }
    public string? BatchCursor { get; set; }
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime CompletedAtUtc { get; set; }
    public int TotalFetched { get; set; }
    public int InsertedCount { get; set; }
    public int DuplicateCount { get; set; }
    public int AnomalyCount { get; set; }
    public int FailedCount { get; set; }
    public string RunStatus { get; set; } = "SUCCESS";
    public string? ErrorMessage { get; set; }
    public List<ProcessedReadingDetail> ProcessedDetails { get; } = [];
}

/// <summary>
/// Captures per-reading outcome details for console inspection.
/// </summary>
public sealed record ProcessedReadingDetail(
    string ExternalReadingId,
    string MeterSerial,
    decimal CurrentValue,
    string OutcomeStatus,
    decimal? ConsumptionDelta,
    decimal? BilledAmount,
    bool IsAnomalous);
