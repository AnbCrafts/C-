using System.Text.Json.Serialization;

namespace Assignment3.Models;

/// <summary>
/// Represents an outage or field-dispatch alert returned by /api/v1/dispatch-alerts.
/// </summary>
public sealed class DispatchAlertDto
{
    [JsonPropertyName("externalTicketId")]
    public string ExternalTicketId { get; set; } = string.Empty;

    [JsonPropertyName("feederId")]
    public string FeederId { get; set; } = string.Empty;

    [JsonPropertyName("meterSerial")]
    public string? MeterSerial { get; set; }

    [JsonPropertyName("alertType")]
    public string AlertType { get; set; } = string.Empty;

    [JsonPropertyName("severity")]
    public string Severity { get; set; } = "MEDIUM";

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = "OPEN";

    [JsonPropertyName("reportedAtUtc")]
    public DateTime ReportedAtUtc { get; set; }
}
