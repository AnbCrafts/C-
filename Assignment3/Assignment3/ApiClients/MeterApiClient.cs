using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Assignment3.Configuration;
using Assignment3.Models;

namespace Assignment3.ApiClients;

/// <summary>
/// Resilient HTTP client for consuming ASP.NET Core Web API metering, tariff, and dispatch endpoints.
/// </summary>
public sealed class MeterApiClient : IMeterApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly int _maxRetries;
    private readonly int _retryBaseDelayMs;

    public MeterApiClient(HttpClient httpClient, ApiSettings settings)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(settings);

        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(settings.BaseUrl.TrimEnd('/') + "/");
        _httpClient.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds > 0 ? settings.TimeoutSeconds : 30);
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Api-Key");
            _httpClient.DefaultRequestHeaders.Add("X-Api-Key", settings.ApiKey);
        }

        if (!string.IsNullOrWhiteSpace(settings.BearerToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", settings.BearerToken);
        }

        _maxRetries = Math.Max(0, settings.MaxRetries);
        _retryBaseDelayMs = Math.Max(100, settings.RetryBaseDelayMs);
    }

    /// <inheritdoc />
    public async Task<MeterReadingBatchResponse> GetMeterReadingsBatchAsync(
        string? feederId = null,
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        string? cursor = null,
        CancellationToken cancellationToken = default)
    {
        string url = BuildQueryUrl(
            "api/v1/meter-readings/batch",
            ("feederId", feederId),
            ("from", fromUtc?.ToString("O")),
            ("to", toUtc?.ToString("O")),
            ("cursor", cursor));

        var batch = await SendAndDeserializeAsync<MeterReadingBatchResponse>(
            url,
            fallbackOnNotFound: () => new MeterReadingBatchResponse(),
            cancellationToken);

        foreach (var reading in batch.Readings)
        {
            reading.RawPayload ??= JsonSerializer.Serialize(reading, JsonOptions);
        }

        return batch;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TariffSlabDto>> GetTariffUpdatesAsync(
        CancellationToken cancellationToken = default)
    {
        return await SendAndDeserializeAsync<List<TariffSlabDto>>(
            "api/v1/tariff-updates",
            fallbackOnNotFound: () => [],
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DispatchAlertDto>> GetDispatchAlertsAsync(
        string? feederId = null,
        CancellationToken cancellationToken = default)
    {
        string url = BuildQueryUrl("api/v1/dispatch-alerts", ("feederId", feederId));

        return await SendAndDeserializeAsync<List<DispatchAlertDto>>(
            url,
            fallbackOnNotFound: () => [],
            cancellationToken);
    }

    private async Task<T> SendAndDeserializeAsync<T>(
        string relativeUrl,
        Func<T> fallbackOnNotFound,
        CancellationToken cancellationToken)
    {
        Exception? lastException = null;

        for (int attempt = 0; attempt <= _maxRetries; attempt++)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, relativeUrl);
                using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);

                string body = await response.Content.ReadAsStringAsync(cancellationToken);

                if (response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Created)
                {
                    return DeserializePayload<T>(relativeUrl, response.StatusCode, body);
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"[API WARN] 404 Not Found for '{relativeUrl}'. Treating as empty result.");
                    return fallbackOnNotFound();
                }

                if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized)
                {
                    string reason = response.StatusCode == HttpStatusCode.Unauthorized
                        ? "Authentication failed (401 Unauthorized). Verify ApiKey/BearerToken."
                        : "Invalid request parameters (400 Bad Request).";

                    throw new ApiClientException($"{reason} Endpoint: {relativeUrl}", response.StatusCode, body);
                }

                if (response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable)
                {
                    if (attempt < _maxRetries)
                    {
                        TimeSpan delay = ResolveRetryDelay(response, attempt);
                        Console.WriteLine(
                            $"[API RETRY] {(int)response.StatusCode} ({response.StatusCode}) from '{relativeUrl}'. " +
                            $"Waiting {delay.TotalMilliseconds:0}ms (attempt {attempt + 1}/{_maxRetries})...");
                        await Task.Delay(delay, cancellationToken);
                        continue;
                    }

                    throw new ApiClientException(
                        $"Endpoint '{relativeUrl}' failed after {_maxRetries + 1} attempts with HTTP {(int)response.StatusCode}.",
                        response.StatusCode,
                        body);
                }

                throw new ApiClientException(
                    $"Unexpected HTTP {(int)response.StatusCode} ({response.StatusCode}) from '{relativeUrl}'.",
                    response.StatusCode,
                    body);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                lastException = ex;
                if (attempt < _maxRetries)
                {
                    TimeSpan delay = CalculateExponentialBackoff(attempt);
                    Console.WriteLine(
                        $"[API RETRY] Transient transport error calling '{relativeUrl}': {ex.Message}. " +
                        $"Retrying in {delay.TotalMilliseconds:0}ms (attempt {attempt + 1}/{_maxRetries})...");
                    await Task.Delay(delay, cancellationToken);
                    continue;
                }
            }
        }

        throw new ApiClientException(
            $"Request to '{relativeUrl}' failed after {_maxRetries + 1} attempts.",
            innerException: lastException);
    }

    private static T DeserializePayload<T>(string relativeUrl, HttpStatusCode statusCode, string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ApiClientException(
                $"Endpoint '{relativeUrl}' returned empty JSON payload with HTTP {(int)statusCode}.",
                statusCode,
                body);
        }

        try
        {
            T? result = JsonSerializer.Deserialize<T>(body, JsonOptions);
            return result ?? throw new ApiClientException(
                $"Endpoint '{relativeUrl}' deserialized to null.",
                statusCode,
                body);
        }
        catch (JsonException ex)
        {
            throw new ApiClientException(
                $"Malformed JSON payload received from '{relativeUrl}': {ex.Message}",
                statusCode,
                body,
                ex);
        }
    }

    private TimeSpan ResolveRetryDelay(HttpResponseMessage response, int attempt)
    {
        if (response.Headers.RetryAfter?.Delta is TimeSpan delta && delta > TimeSpan.Zero)
            return delta;

        if (response.Headers.RetryAfter?.Date is DateTimeOffset retryDate)
        {
            TimeSpan until = retryDate - DateTimeOffset.UtcNow;
            if (until > TimeSpan.Zero)
                return until;
        }

        return CalculateExponentialBackoff(attempt);
    }

    private TimeSpan CalculateExponentialBackoff(int attempt)
    {
        double ms = _retryBaseDelayMs * Math.Pow(2, attempt);
        return TimeSpan.FromMilliseconds(Math.Min(ms, 15_000));
    }

    private static string BuildQueryUrl(string basePath, params (string Key, string? Value)[] parameters)
    {
        var pairs = new List<string>();
        foreach (var (key, value) in parameters)
        {
            if (!string.IsNullOrWhiteSpace(value))
                pairs.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value)}");
        }

        return pairs.Count == 0 ? basePath : $"{basePath}?{string.Join('&', pairs)}";
    }
}
