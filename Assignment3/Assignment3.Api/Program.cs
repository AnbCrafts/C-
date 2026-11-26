using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string ExpectedApiKey = "dev-utility-key-123";
const int PageSize = 3;

// Thread-safe in-memory stores simulating live substation/vendor API feeds
object storeLock = new();

var readingsStore = new List<ApiMeterReading>
{
    new("EXT-RD-101", "MTR-9001", "FDR-01", "CUR-P1", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 1560.50m),
    new("EXT-RD-102", "MTR-9002", "FDR-01", "CUR-P1", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 640.25m),
    new("EXT-RD-002", "MTR-9001", "FDR-01", "CUR-P1", new DateTime(2026, 11, 25, 0, 0, 0, DateTimeKind.Utc), 1430.00m),
    new("EXT-RD-103", "MTR-9003", "FDR-02", "CUR-P2", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 14850.00m),
    new("EXT-RD-104", "MTR-9004", "FDR-02", "CUR-P2", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 350.00m),
    new("EXT-RD-105", "MTR-UNKNOWN-99", "FDR-02", "CUR-P2", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 120.00m)
};

var tariffsStore = new List<ApiTariffSlab>
{
    new("RES-T1", "RESIDENTIAL", 0.0000m, 100.0000m, 4.6500m, 50.00m, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), null, true),
    new("EV-T1", "EV_CHARGING", 0.0000m, null, 7.2500m, 120.00m, new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), null, true)
};

var alertsStore = new List<ApiDispatchAlert>
{
    new("TKT-6001", "FDR-01", "MTR-9002", "VOLTAGE_DROP", "MEDIUM", "Line voltage dipped below 205V for 12 minutes.", "OPEN", new DateTime(2026, 11, 26, 5, 15, 0, DateTimeKind.Utc)),
    new("TKT-6002", "FDR-02", "MTR-9004", "TAMPER", "HIGH", "Repeated negative delta detected on smart meter MTR-9004.", "OPEN", new DateTime(2026, 11, 26, 6, 5, 0, DateTimeKind.Utc))
};

// API-key / Bearer authentication middleware for /api/* routes
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        bool hasValidKey = context.Request.Headers.TryGetValue("X-Api-Key", out var apiKey)
                           && string.Equals(apiKey.ToString(), ExpectedApiKey, StringComparison.Ordinal);

        bool hasBearer = context.Request.Headers.Authorization.ToString()
            .StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase);

        if (!hasValidKey && !hasBearer)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing or invalid X-Api-Key / Bearer token." });
            return;
        }
    }

    await next();
});

app.MapGet("/", () => Results.Ok(new
{
    service = "Assignment3 Utility Telemetry Web API",
    status = "Running",
    endpoints = new[]
    {
        "GET  /api/v1/meter-readings/batch",
        "POST /api/v1/meter-readings",
        "GET  /api/v1/tariff-updates",
        "POST /api/v1/tariff-updates",
        "GET  /api/v1/dispatch-alerts",
        "POST /api/v1/dispatch-alerts"
    }
}));

// 1A. GET Meter Readings Batch (supports feederId, from, to, cursor pagination, and simulate)
app.MapGet("/api/v1/meter-readings/batch", (
    string? feederId,
    DateTime? from,
    DateTime? to,
    string? cursor,
    string? simulate) =>
{
    if (!string.IsNullOrWhiteSpace(simulate))
    {
        return simulate.ToLowerInvariant() switch
        {
            "400" => Results.BadRequest(new { error = "Simulated 400 Bad Request." }),
            "404" => Results.NotFound(new { error = "Simulated 404 Not Found." }),
            "429" => Results.StatusCode(StatusCodes.Status429TooManyRequests),
            "503" => Results.StatusCode(StatusCodes.Status503ServiceUnavailable),
            "malformed" => Results.Text("{ invalid-json-payload ", "application/json"),
            _ => Results.BadRequest(new { error = $"Unknown simulate value '{simulate}'." })
        };
    }

    List<ApiMeterReading> filtered;
    lock (storeLock)
    {
        filtered = readingsStore
            .Where(r => string.IsNullOrWhiteSpace(feederId) || string.Equals(r.FeederId, feederId, StringComparison.OrdinalIgnoreCase))
            .Where(r => !from.HasValue || r.ReadingTimestampUtc >= from.Value)
            .Where(r => !to.HasValue || r.ReadingTimestampUtc <= to.Value)
            .ToList();
    }

    int pageIndex = 0;
    if (!string.IsNullOrWhiteSpace(cursor) && cursor.StartsWith("PAGE-", StringComparison.OrdinalIgnoreCase))
    {
        _ = int.TryParse(cursor["PAGE-".Length..], out pageIndex);
        pageIndex = Math.Max(0, pageIndex - 1);
    }

    var pageItems = filtered.Skip(pageIndex * PageSize).Take(PageSize).ToList();
    bool hasMore = (pageIndex + 1) * PageSize < filtered.Count;
    string currentCursor = $"PAGE-{pageIndex + 1}";
    string? nextCursor = hasMore ? $"PAGE-{pageIndex + 2}" : null;

    return Results.Ok(new
    {
        batchCursor = currentCursor,
        nextCursor,
        hasMore,
        readings = pageItems
    });
});

// 1B. POST New Meter Reading into the API feed
app.MapPost("/api/v1/meter-readings", (ApiMeterReading input) =>
{
    if (string.IsNullOrWhiteSpace(input.ExternalReadingId) || string.IsNullOrWhiteSpace(input.MeterSerial))
        return Results.BadRequest(new { error = "externalReadingId and meterSerial are required." });

    var item = input with
    {
        BatchCursor = string.IsNullOrWhiteSpace(input.BatchCursor) ? "CUR-CUSTOM" : input.BatchCursor,
        ReadingTimestampUtc = input.ReadingTimestampUtc == default ? DateTime.UtcNow : input.ReadingTimestampUtc
    };

    lock (storeLock)
    {
        readingsStore.Add(item);
    }

    return Results.Created($"/api/v1/meter-readings/{item.ExternalReadingId}", item);
});

// 2A. GET Tariff Updates
app.MapGet("/api/v1/tariff-updates", () =>
{
    lock (storeLock)
    {
        return Results.Ok(tariffsStore.ToList());
    }
});

// 2B. POST New / Updated Tariff Slab
app.MapPost("/api/v1/tariff-updates", (ApiTariffSlab input) =>
{
    if (string.IsNullOrWhiteSpace(input.SlabCode) || input.RatePerUnit < 0)
        return Results.BadRequest(new { error = "slabCode and non-negative ratePerUnit are required." });

    lock (storeLock)
    {
        tariffsStore.Add(input);
    }

    return Results.Created($"/api/v1/tariff-updates/{input.SlabCode}", input);
});

// 3A. GET Dispatch Alerts
app.MapGet("/api/v1/dispatch-alerts", (string? feederId) =>
{
    lock (storeLock)
    {
        var filtered = string.IsNullOrWhiteSpace(feederId)
            ? alertsStore.ToList()
            : alertsStore.Where(a => string.Equals(a.FeederId, feederId, StringComparison.OrdinalIgnoreCase)).ToList();

        return Results.Ok(filtered);
    }
});

// 3B. POST New Dispatch Alert
app.MapPost("/api/v1/dispatch-alerts", (ApiDispatchAlert input) =>
{
    if (string.IsNullOrWhiteSpace(input.ExternalTicketId) || string.IsNullOrWhiteSpace(input.FeederId))
        return Results.BadRequest(new { error = "externalTicketId and feederId are required." });

    var item = input with
    {
        ReportedAtUtc = input.ReportedAtUtc == default ? DateTime.UtcNow : input.ReportedAtUtc
    };

    lock (storeLock)
    {
        alertsStore.Add(item);
    }

    return Results.Created($"/api/v1/dispatch-alerts/{item.ExternalTicketId}", item);
});

app.Run();

internal sealed record ApiMeterReading(
    string ExternalReadingId,
    string MeterSerial,
    string FeederId,
    string BatchCursor,
    DateTime ReadingTimestampUtc,
    decimal CurrentValue);

internal sealed record ApiTariffSlab(
    string SlabCode,
    string ConsumerCategory,
    decimal MinUnits,
    decimal? MaxUnits,
    decimal RatePerUnit,
    decimal FixedCharge,
    DateTime EffectiveFrom,
    DateTime? EffectiveTo,
    bool IsActive);

internal sealed record ApiDispatchAlert(
    string ExternalTicketId,
    string FeederId,
    string? MeterSerial,
    string AlertType,
    string Severity,
    string? Description,
    string Status,
    DateTime ReportedAtUtc);
