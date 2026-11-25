var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string ExpectedApiKey = "dev-utility-key-123";

// Simple API-key authentication middleware for /api/* routes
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

app.MapGet("/", () => Results.Ok(new { service = "Assignment3 Utility Telemetry Web API", status = "Running" }));

// 1. Meter Readings Batch (supports feederId, from, to, cursor pagination, and simulate)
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

    var page1 = new List<ApiMeterReading>
    {
        new("EXT-RD-101", "MTR-9001", "FDR-01", "CUR-20261126-P1", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 1560.50m),
        new("EXT-RD-102", "MTR-9002", "FDR-01", "CUR-20261126-P1", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 640.25m),
        // Duplicate of seed data to demonstrate idempotency
        new("EXT-RD-002", "MTR-9001", "FDR-01", "CUR-20261126-P1", new DateTime(2026, 11, 25, 0, 0, 0, DateTimeKind.Utc), 1430.00m)
    };

    var page2 = new List<ApiMeterReading>
    {
        // High-variance commercial reading (> 5000 kWh delta vs 8920)
        new("EXT-RD-103", "MTR-9003", "FDR-02", "CUR-20261126-P2", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 14850.00m),
        // Negative delta reading on MTR-9004 (vs 410.00)
        new("EXT-RD-104", "MTR-9004", "FDR-02", "CUR-20261126-P2", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 350.00m),
        // Unknown meter serial
        new("EXT-RD-105", "MTR-UNKNOWN-99", "FDR-02", "CUR-20261126-P2", new DateTime(2026, 11, 26, 6, 0, 0, DateTimeKind.Utc), 120.00m)
    };

    bool isSecondPage = string.Equals(cursor, "CUR-20261126-P2", StringComparison.OrdinalIgnoreCase);
    var selected = isSecondPage ? page2 : page1;

    var filtered = selected
        .Where(r => string.IsNullOrWhiteSpace(feederId) || string.Equals(r.FeederId, feederId, StringComparison.OrdinalIgnoreCase))
        .Where(r => !from.HasValue || r.ReadingTimestampUtc >= from.Value)
        .Where(r => !to.HasValue || r.ReadingTimestampUtc <= to.Value)
        .ToList();

    return Results.Ok(new
    {
        batchCursor = isSecondPage ? "CUR-20261126-P2" : "CUR-20261126-P1",
        nextCursor = isSecondPage ? (string?)null : "CUR-20261126-P2",
        hasMore = !isSecondPage,
        readings = filtered
    });
});

// 2. Tariff Updates
app.MapGet("/api/v1/tariff-updates", () =>
{
    var slabs = new[]
    {
        new
        {
            slabCode = "RES-T1",
            consumerCategory = "RESIDENTIAL",
            minUnits = 0.0000m,
            maxUnits = (decimal?)100.0000m,
            ratePerUnit = 4.6500m,
            fixedCharge = 50.00m,
            effectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            effectiveTo = (DateTime?)null,
            isActive = true
        },
        new
        {
            slabCode = "EV-T1",
            consumerCategory = "EV_CHARGING",
            minUnits = 0.0000m,
            maxUnits = (decimal?)null,
            ratePerUnit = 7.2500m,
            fixedCharge = 120.00m,
            effectiveFrom = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            effectiveTo = (DateTime?)null,
            isActive = true
        }
    };

    return Results.Ok(slabs);
});

// 3. Dispatch Alerts
app.MapGet("/api/v1/dispatch-alerts", (string? feederId) =>
{
    var alerts = new[]
    {
        new
        {
            externalTicketId = "TKT-6001",
            feederId = "FDR-01",
            meterSerial = (string?)"MTR-9002",
            alertType = "VOLTAGE_DROP",
            severity = "MEDIUM",
            description = "Line voltage dipped below 205V for 12 minutes.",
            status = "OPEN",
            reportedAtUtc = new DateTime(2026, 11, 26, 5, 15, 0, DateTimeKind.Utc)
        },
        new
        {
            externalTicketId = "TKT-6002",
            feederId = "FDR-02",
            meterSerial = (string?)"MTR-9004",
            alertType = "TAMPER",
            severity = "HIGH",
            description = "Repeated negative delta detected on smart meter MTR-9004.",
            status = "OPEN",
            reportedAtUtc = new DateTime(2026, 11, 26, 6, 5, 0, DateTimeKind.Utc)
        }
    };

    var filtered = string.IsNullOrWhiteSpace(feederId)
        ? alerts
        : alerts.Where(a => string.Equals(a.feederId, feederId, StringComparison.OrdinalIgnoreCase)).ToArray();

    return Results.Ok(filtered);
});

app.Run();

internal sealed record ApiMeterReading(
    string ExternalReadingId,
    string MeterSerial,
    string FeederId,
    string BatchCursor,
    DateTime ReadingTimestampUtc,
    decimal CurrentValue);
