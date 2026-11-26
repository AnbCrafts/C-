using System.Net;
using Assignment3.Models;

namespace Assignment3.ApiClients;

/// <summary>
/// Contract for querying and publishing utility smart-meter, tariff, and dispatch endpoints.
/// </summary>
public interface IMeterApiClient
{
    Task<MeterReadingBatchResponse> GetMeterReadingsBatchAsync(
        string? feederId = null,
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        string? cursor = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TariffSlabDto>> GetTariffUpdatesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DispatchAlertDto>> GetDispatchAlertsAsync(
        string? feederId = null,
        CancellationToken cancellationToken = default);

    Task<MeterReadingDto> PostMeterReadingAsync(
        MeterReadingDto reading,
        CancellationToken cancellationToken = default);

    Task<TariffSlabDto> PostTariffSlabAsync(
        TariffSlabDto slab,
        CancellationToken cancellationToken = default);

    Task<DispatchAlertDto> PostDispatchAlertAsync(
        DispatchAlertDto alert,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Structured exception raised when an API endpoint fails or returns an invalid payload.
/// </summary>
public sealed class ApiClientException : Exception
{
    public HttpStatusCode? StatusCode { get; }
    public string? ResponseBody { get; }

    public ApiClientException(string message, HttpStatusCode? statusCode = null, string? responseBody = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}
