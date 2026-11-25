using System.Text.Json.Serialization;

namespace Assignment3.Models;

/// <summary>
/// Represents a tariff pricing slab returned by /api/v1/tariff-updates.
/// </summary>
public sealed class TariffSlabDto
{
    [JsonPropertyName("slabCode")]
    public string SlabCode { get; set; } = string.Empty;

    [JsonPropertyName("consumerCategory")]
    public string ConsumerCategory { get; set; } = "RESIDENTIAL";

    [JsonPropertyName("minUnits")]
    public decimal MinUnits { get; set; }

    [JsonPropertyName("maxUnits")]
    public decimal? MaxUnits { get; set; }

    [JsonPropertyName("ratePerUnit")]
    public decimal RatePerUnit { get; set; }

    [JsonPropertyName("fixedCharge")]
    public decimal FixedCharge { get; set; }

    [JsonPropertyName("effectiveFrom")]
    public DateTime EffectiveFrom { get; set; }

    [JsonPropertyName("effectiveTo")]
    public DateTime? EffectiveTo { get; set; }

    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; } = true;
}
