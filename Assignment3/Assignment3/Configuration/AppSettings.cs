using Microsoft.Extensions.Configuration;

namespace Assignment3.Configuration;

/// <summary>
/// Strongly typed application configuration bound from appsettings.json.
/// </summary>
public sealed class AppSettings
{
    public ConnectionStringsSettings ConnectionStrings { get; set; } = new();
    public ApiSettings ApiSettings { get; set; } = new();
    public ReconciliationSettings ReconciliationSettings { get; set; } = new();

    public static AppSettings Load(string basePath)
    {
        IConfigurationRoot config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = new AppSettings();
        config.Bind(settings);
        settings.Validate();
        return settings;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ConnectionStrings.DefaultConnection))
            throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required in appsettings.json.");

        if (string.IsNullOrWhiteSpace(ApiSettings.BaseUrl) || !Uri.TryCreate(ApiSettings.BaseUrl, UriKind.Absolute, out _))
            throw new InvalidOperationException("ApiSettings:BaseUrl must be a valid absolute URI in appsettings.json.");
    }
}

public sealed class ConnectionStringsSettings
{
    public string DefaultConnection { get; set; } = string.Empty;
}

public sealed class ApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string? ApiKey { get; set; }
    public string? BearerToken { get; set; }
    public int TimeoutSeconds { get; set; } = 30;
    public int MaxRetries { get; set; } = 3;
    public int RetryBaseDelayMs { get; set; } = 500;
}

public sealed class ReconciliationSettings
{
    public decimal HighVarianceThreshold { get; set; } = 5000m;
    public int SqlCommandTimeoutSeconds { get; set; } = 30;
}
