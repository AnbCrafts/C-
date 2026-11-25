using Assignment3.Models;

namespace Assignment3.Repositories;

/// <summary>
/// Contract for ADO.NET stored-procedure persistence in the Assignment3 schema.
/// </summary>
public interface IMeterReconciliationRepository
{
    /// <summary>
    /// Executes usp_UpsertMeterReading and usp_CalculateConsumptionDelta atomically inside one SQL transaction.
    /// </summary>
    Task<ReadingIngestionOutcome> IngestReadingWithDeltaAsync(
        Guid runId,
        MeterReadingDto reading,
        decimal highVarianceThreshold,
        CancellationToken cancellationToken = default);

    Task<ReadingUpsertResult> UpsertMeterReadingAsync(
        Guid? runId,
        MeterReadingDto reading,
        CancellationToken cancellationToken = default);

    Task<ConsumptionDeltaResult> CalculateConsumptionDeltaAsync(
        long readingId,
        Guid? runId,
        decimal highVarianceThreshold,
        CancellationToken cancellationToken = default);

    Task<long> LogAnomalyReadingAsync(
        Guid? runId,
        string? externalReadingId,
        string meterSerial,
        DateTime? readingTimestampUtc,
        decimal? previousValue,
        decimal? reportedValue,
        decimal? varianceDelta,
        string anomalyType,
        string reason,
        string? rawPayload,
        CancellationToken cancellationToken = default);

    Task<long> LogReconciliationRunAsync(
        ReconciliationRunResult result,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AnomalousReadingRecord>> GetAnomalousReadingsAsync(
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        string? anomalyType = null,
        decimal? minAbsVariance = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReconciliationSummaryRecord>> GetReconciliationSummaryAsync(
        Guid? runId = null,
        string? feederId = null,
        int topN = 20,
        CancellationToken cancellationToken = default);

    Task<UpsertActionResult<int>> UpsertTariffSlabAsync(
        TariffSlabDto slab,
        CancellationToken cancellationToken = default);

    Task<UpsertActionResult<long>> UpsertDispatchAlertAsync(
        DispatchAlertDto alert,
        CancellationToken cancellationToken = default);
}

public sealed record ReadingUpsertResult(long? ReadingId, string ProcessStatus, int ReturnCode);

public sealed record ConsumptionDeltaResult(decimal ConsumptionDelta, decimal BilledAmount, bool IsAnomalous, int ReturnCode);

public sealed record ReadingIngestionOutcome(
    long? ReadingId,
    string ProcessStatus,
    decimal? ConsumptionDelta,
    decimal? BilledAmount,
    bool IsAnomalous);

public sealed record UpsertActionResult<TId>(TId Id, string ActionTaken, int ReturnCode);
