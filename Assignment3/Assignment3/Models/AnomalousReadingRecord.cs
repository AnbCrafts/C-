namespace Assignment3.Models;

/// <summary>
/// Represents a row returned by Assignment3.usp_GetAnomalousReadings.
/// </summary>
public sealed class AnomalousReadingRecord
{
    public long AnomalyId { get; set; }
    public Guid? RunId { get; set; }
    public string? ExternalReadingId { get; set; }
    public string MeterSerial { get; set; } = string.Empty;
    public string? FeederId { get; set; }
    public string? AccountNumber { get; set; }
    public string? ConsumerName { get; set; }
    public DateTime? ReadingTimestampUtc { get; set; }
    public decimal? PreviousValue { get; set; }
    public decimal? ReportedValue { get; set; }
    public decimal? VarianceDelta { get; set; }
    public string AnomalyType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime LoggedAtUtc { get; set; }
}
