namespace Assignment3.Models;

/// <summary>
/// Represents a row returned by Assignment3.usp_GetReconciliationSummary.
/// </summary>
public sealed class ReconciliationSummaryRecord
{
    public long AuditId { get; set; }
    public Guid RunId { get; set; }
    public string? FeederId { get; set; }
    public string? BatchCursor { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime CompletedAtUtc { get; set; }
    public int TotalFetched { get; set; }
    public int InsertedCount { get; set; }
    public int DuplicateCount { get; set; }
    public int AnomalyCount { get; set; }
    public int FailedCount { get; set; }
    public string RunStatus { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}
