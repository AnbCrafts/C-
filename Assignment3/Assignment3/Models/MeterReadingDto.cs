using System.Text.Json.Serialization;

namespace Assignment3.Models;

/// <summary>
/// Represents a single smart-meter consumption snapshot returned by /api/v1/meter-readings/batch.
/// </summary>
public sealed class MeterReadingDto
{
    [JsonPropertyName("externalReadingId")]
    public string ExternalReadingId { get; set; } = string.Empty;

    [JsonPropertyName("meterSerial")]
    public string MeterSerial { get; set; } = string.Empty;

    [JsonPropertyName("feederId")]
    public string? FeederId { get; set; }

    [JsonPropertyName("batchCursor")]
    public string? BatchCursor { get; set; }

    [JsonPropertyName("readingTimestampUtc")]
    public DateTime ReadingTimestampUtc { get; set; }

    [JsonPropertyName("currentValue")]
    public decimal CurrentValue { get; set; }

    /// <summary>
    /// Stores the raw serialized payload for anomaly audit logging (not deserialized from API).
    /// </summary>
    [JsonIgnore]
    public string? RawPayload { get; set; }
}

/// <summary>
/// Represents a paginated batch response from /api/v1/meter-readings/batch.
/// </summary>
public sealed class MeterReadingBatchResponse
{
    [JsonPropertyName("batchCursor")]
    public string? BatchCursor { get; set; }

    [JsonPropertyName("nextCursor")]
    public string? NextCursor { get; set; }

    [JsonPropertyName("hasMore")]
    public bool HasMore { get; set; }

    [JsonPropertyName("readings")]
    public List<MeterReadingDto> Readings { get; set; } = [];
}
