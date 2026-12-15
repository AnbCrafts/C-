using System.Data;
using Assignment3.Models;
using Microsoft.Data.SqlClient;

namespace Assignment3.Repositories;

/// <summary>
/// ADO.NET repository invoking Assignment3 stored procedures with explicit parameterized commands.
/// </summary>
public sealed class MeterReconciliationRepository : IMeterReconciliationRepository
{
    private readonly string _connectionString;
    private readonly int _commandTimeoutSeconds;

    public MeterReconciliationRepository(string connectionString, int commandTimeoutSeconds = 30)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

        _connectionString = connectionString;
        _commandTimeoutSeconds = commandTimeoutSeconds > 0 ? commandTimeoutSeconds : 30;
    }

    /// <inheritdoc />
    public async Task<ReadingIngestionOutcome> IngestReadingWithDeltaAsync(
        Guid runId,
        MeterReadingDto reading,
        decimal highVarianceThreshold,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reading);

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync(cancellationToken);
        try
        {
            var upsertResult = await ExecuteUpsertMeterReadingAsync(
                conn, tx, runId, reading, cancellationToken);

            // Only calculate delta & billing for newly inserted valid readings
            if (!string.Equals(upsertResult.ProcessStatus, "INSERTED", StringComparison.OrdinalIgnoreCase)
                || !upsertResult.ReadingId.HasValue)
            {
                await tx.CommitAsync(cancellationToken);
                bool isAnomalyStatus = string.Equals(upsertResult.ProcessStatus, "UNKNOWN_METER", StringComparison.OrdinalIgnoreCase)
                                    || string.Equals(upsertResult.ProcessStatus, "ANOMALOUS", StringComparison.OrdinalIgnoreCase);

                return new ReadingIngestionOutcome(
                    upsertResult.ReadingId,
                    upsertResult.ProcessStatus,
                    null,
                    null,
                    isAnomalyStatus);
            }

            var deltaResult = await ExecuteCalculateConsumptionDeltaAsync(
                conn, tx, upsertResult.ReadingId.Value, runId, highVarianceThreshold, cancellationToken);

            await tx.CommitAsync(cancellationToken);

            return new ReadingIngestionOutcome(
                upsertResult.ReadingId,
                upsertResult.ProcessStatus,
                deltaResult.ConsumptionDelta,
                deltaResult.BilledAmount,
                deltaResult.IsAnomalous);
        }
        catch
        {
            await SafeRollbackAsync(tx, cancellationToken);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<ReadingUpsertResult> UpsertMeterReadingAsync(
        Guid? runId,
        MeterReadingDto reading,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reading);

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        return await ExecuteUpsertMeterReadingAsync(conn, null, runId, reading, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ConsumptionDeltaResult> CalculateConsumptionDeltaAsync(
        long readingId,
        Guid? runId,
        decimal highVarianceThreshold,
        CancellationToken cancellationToken = default)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        return await ExecuteCalculateConsumptionDeltaAsync(
            conn, null, readingId, runId, highVarianceThreshold, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<long> LogAnomalyReadingAsync(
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
        CancellationToken cancellationToken = default)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = CreateStoredProcCommand("Assignment3.usp_LogAnomalyReading", conn);

        AddParam(cmd, "@RunId", SqlDbType.UniqueIdentifier, runId);
        AddVarCharParam(cmd, "@ExternalReadingId", 64, externalReadingId);
        AddVarCharParam(cmd, "@MeterSerial", 50, meterSerial);
        AddDateTime2Param(cmd, "@ReadingTimestampUtc", readingTimestampUtc);
        AddDecimalParam(cmd, "@PreviousValue", 18, 4, previousValue);
        AddDecimalParam(cmd, "@ReportedValue", 18, 4, reportedValue);
        AddDecimalParam(cmd, "@VarianceDelta", 18, 4, varianceDelta);
        AddVarCharParam(cmd, "@AnomalyType", 40, anomalyType);
        AddNVarCharParam(cmd, "@Reason", 400, reason);
        AddNVarCharParam(cmd, "@RawPayload", -1, rawPayload);

        var anomalyIdParam = AddOutputParam(cmd, "@AnomalyId", SqlDbType.BigInt);
        AddReturnValueParam(cmd);

        await cmd.ExecuteNonQueryAsync(cancellationToken);

        return anomalyIdParam.Value is long id ? id : Convert.ToInt64(anomalyIdParam.Value);
    }

    /// <inheritdoc />
    public async Task<long> LogReconciliationRunAsync(
        ReconciliationRunResult result,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(result);

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = CreateStoredProcCommand("Assignment3.usp_LogReconciliationRun", conn);

        AddParam(cmd, "@RunId", SqlDbType.UniqueIdentifier, result.RunId);
        AddVarCharParam(cmd, "@FeederId", 30, result.FeederId);
        AddVarCharParam(cmd, "@BatchCursor", 100, result.BatchCursor);
        AddDateTime2Param(cmd, "@StartedAtUtc", result.StartedAtUtc);
        AddParam(cmd, "@TotalFetched", SqlDbType.Int, result.TotalFetched);
        AddParam(cmd, "@InsertedCount", SqlDbType.Int, result.InsertedCount);
        AddParam(cmd, "@DuplicateCount", SqlDbType.Int, result.DuplicateCount);
        AddParam(cmd, "@AnomalyCount", SqlDbType.Int, result.AnomalyCount);
        AddParam(cmd, "@FailedCount", SqlDbType.Int, result.FailedCount);
        AddVarCharParam(cmd, "@RunStatus", 20, result.RunStatus);
        AddNVarCharParam(cmd, "@ErrorMessage", -1, result.ErrorMessage);

        var auditIdParam = AddOutputParam(cmd, "@AuditId", SqlDbType.BigInt);
        AddReturnValueParam(cmd);

        await cmd.ExecuteNonQueryAsync(cancellationToken);

        long auditId = auditIdParam.Value is long id ? id : Convert.ToInt64(auditIdParam.Value);
        result.AuditId = auditId;
        return auditId;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<AnomalousReadingRecord>> GetAnomalousReadingsAsync(
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        string? anomalyType = null,
        decimal? minAbsVariance = null,
        CancellationToken cancellationToken = default)
    {
        var records = new List<AnomalousReadingRecord>();

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = CreateStoredProcCommand("Assignment3.usp_GetAnomalousReadings", conn);

        AddDateTime2Param(cmd, "@FromUtc", fromUtc);
        AddDateTime2Param(cmd, "@ToUtc", toUtc);
        AddVarCharParam(cmd, "@AnomalyType", 40, anomalyType);
        AddDecimalParam(cmd, "@MinAbsVariance", 18, 4, minAbsVariance);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        int oAnomalyId = reader.GetOrdinal("AnomalyId");
        int oRunId = reader.GetOrdinal("RunId");
        int oExtId = reader.GetOrdinal("ExternalReadingId");
        int oSerial = reader.GetOrdinal("MeterSerial");
        int oFeeder = reader.GetOrdinal("FeederId");
        int oAccount = reader.GetOrdinal("AccountNumber");
        int oConsumer = reader.GetOrdinal("ConsumerName");
        int oReadingTs = reader.GetOrdinal("ReadingTimestampUtc");
        int oPrev = reader.GetOrdinal("PreviousValue");
        int oReported = reader.GetOrdinal("ReportedValue");
        int oVariance = reader.GetOrdinal("VarianceDelta");
        int oType = reader.GetOrdinal("AnomalyType");
        int oReason = reader.GetOrdinal("Reason");
        int oLoggedAt = reader.GetOrdinal("LoggedAtUtc");

        while (await reader.ReadAsync(cancellationToken))
        {
            records.Add(new AnomalousReadingRecord
            {
                AnomalyId = reader.GetInt64(oAnomalyId),
                RunId = GetNullableGuid(reader, oRunId),
                ExternalReadingId = GetNullableString(reader, oExtId),
                MeterSerial = reader.GetString(oSerial),
                FeederId = GetNullableString(reader, oFeeder),
                AccountNumber = GetNullableString(reader, oAccount),
                ConsumerName = GetNullableString(reader, oConsumer),
                ReadingTimestampUtc = GetNullableDateTime(reader, oReadingTs),
                PreviousValue = GetNullableDecimal(reader, oPrev),
                ReportedValue = GetNullableDecimal(reader, oReported),
                VarianceDelta = GetNullableDecimal(reader, oVariance),
                AnomalyType = reader.GetString(oType),
                Reason = reader.GetString(oReason),
                LoggedAtUtc = reader.GetDateTime(oLoggedAt)
            });
        }

        return records;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ReconciliationSummaryRecord>> GetReconciliationSummaryAsync(
        Guid? runId = null,
        string? feederId = null,
        int topN = 20,
        CancellationToken cancellationToken = default)
    {
        var summaries = new List<ReconciliationSummaryRecord>();

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = CreateStoredProcCommand("Assignment3.usp_GetReconciliationSummary", conn);

        AddParam(cmd, "@RunId", SqlDbType.UniqueIdentifier, runId);
        AddVarCharParam(cmd, "@FeederId", 30, feederId);
        AddParam(cmd, "@TopN", SqlDbType.Int, topN);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        int oAuditId = reader.GetOrdinal("AuditId");
        int oRunId = reader.GetOrdinal("RunId");
        int oFeeder = reader.GetOrdinal("FeederId");
        int oCursor = reader.GetOrdinal("BatchCursor");
        int oStarted = reader.GetOrdinal("StartedAtUtc");
        int oCompleted = reader.GetOrdinal("CompletedAtUtc");
        int oFetched = reader.GetOrdinal("TotalFetched");
        int oInserted = reader.GetOrdinal("InsertedCount");
        int oDuplicate = reader.GetOrdinal("DuplicateCount");
        int oAnomaly = reader.GetOrdinal("AnomalyCount");
        int oFailed = reader.GetOrdinal("FailedCount");
        int oStatus = reader.GetOrdinal("RunStatus");
        int oError = reader.GetOrdinal("ErrorMessage");

        while (await reader.ReadAsync(cancellationToken))
        {
            summaries.Add(new ReconciliationSummaryRecord
            {
                AuditId = reader.GetInt64(oAuditId),
                RunId = reader.GetGuid(oRunId),
                FeederId = GetNullableString(reader, oFeeder),
                BatchCursor = GetNullableString(reader, oCursor),
                StartedAtUtc = reader.GetDateTime(oStarted),
                CompletedAtUtc = reader.GetDateTime(oCompleted),
                TotalFetched = reader.GetInt32(oFetched),
                InsertedCount = reader.GetInt32(oInserted),
                DuplicateCount = reader.GetInt32(oDuplicate),
                AnomalyCount = reader.GetInt32(oAnomaly),
                FailedCount = reader.GetInt32(oFailed),
                RunStatus = reader.GetString(oStatus),
                ErrorMessage = GetNullableString(reader, oError)
            });
        }

        return summaries;
    }

    /// <inheritdoc />
    public async Task<UpsertActionResult<int>> UpsertTariffSlabAsync(
        TariffSlabDto slab,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(slab);

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = CreateStoredProcCommand("Assignment3.usp_UpsertTariffSlab", conn);

        AddVarCharParam(cmd, "@SlabCode", 30, slab.SlabCode);
        AddVarCharParam(cmd, "@ConsumerCategory", 30, slab.ConsumerCategory);
        AddDecimalParam(cmd, "@MinUnits", 18, 4, slab.MinUnits);
        AddDecimalParam(cmd, "@MaxUnits", 18, 4, slab.MaxUnits);
        AddDecimalParam(cmd, "@RatePerUnit", 18, 4, slab.RatePerUnit);
        AddDecimalParam(cmd, "@FixedCharge", 18, 2, slab.FixedCharge);
        AddDateTime2Param(cmd, "@EffectiveFrom", slab.EffectiveFrom);
        AddDateTime2Param(cmd, "@EffectiveTo", slab.EffectiveTo);
        AddParam(cmd, "@IsActive", SqlDbType.Bit, slab.IsActive);

        var idParam = AddOutputParam(cmd, "@TariffSlabId", SqlDbType.Int);
        var actionParam = AddVarCharOutputParam(cmd, "@ActionTaken", 20);
        var returnParam = AddReturnValueParam(cmd);

        await cmd.ExecuteNonQueryAsync(cancellationToken);

        int id = idParam.Value == DBNull.Value ? 0 : Convert.ToInt32(idParam.Value);
        string action = actionParam.Value == DBNull.Value ? string.Empty : (string)actionParam.Value;
        int returnCode = returnParam.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParam.Value);

        return new UpsertActionResult<int>(id, action, returnCode);
    }

    /// <inheritdoc />
    public async Task<UpsertActionResult<long>> UpsertDispatchAlertAsync(
        DispatchAlertDto alert,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(alert);

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        await using var cmd = CreateStoredProcCommand("Assignment3.usp_UpsertDispatchAlert", conn);

        AddVarCharParam(cmd, "@ExternalTicketId", 64, alert.ExternalTicketId);
        AddVarCharParam(cmd, "@FeederId", 30, alert.FeederId);
        AddVarCharParam(cmd, "@MeterSerial", 50, alert.MeterSerial);
        AddVarCharParam(cmd, "@AlertType", 40, alert.AlertType);
        AddVarCharParam(cmd, "@Severity", 20, alert.Severity);
        AddNVarCharParam(cmd, "@Description", 500, alert.Description);
        AddVarCharParam(cmd, "@Status", 20, alert.Status);
        AddDateTime2Param(cmd, "@ReportedAtUtc", alert.ReportedAtUtc);

        var idParam = AddOutputParam(cmd, "@DispatchAlertId", SqlDbType.BigInt);
        var actionParam = AddVarCharOutputParam(cmd, "@ActionTaken", 20);
        var returnParam = AddReturnValueParam(cmd);

        await cmd.ExecuteNonQueryAsync(cancellationToken);

        long id = idParam.Value == DBNull.Value ? 0L : Convert.ToInt64(idParam.Value);
        string action = actionParam.Value == DBNull.Value ? string.Empty : (string)actionParam.Value;
        int returnCode = returnParam.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParam.Value);

        return new UpsertActionResult<long>(id, action, returnCode);
    }

    private async Task<ReadingUpsertResult> ExecuteUpsertMeterReadingAsync(
        SqlConnection conn,
        SqlTransaction? tx,
        Guid? runId,
        MeterReadingDto reading,
        CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand("Assignment3.usp_UpsertMeterReading", conn, tx);

        AddParam(cmd, "@RunId", SqlDbType.UniqueIdentifier, runId);
        AddVarCharParam(cmd, "@ExternalReadingId", 64, reading.ExternalReadingId);
        AddVarCharParam(cmd, "@MeterSerial", 50, reading.MeterSerial);
        AddVarCharParam(cmd, "@BatchCursor", 100, reading.BatchCursor);
        AddDateTime2Param(cmd, "@ReadingTimestampUtc", reading.ReadingTimestampUtc);
        AddDecimalParam(cmd, "@CurrentValue", 18, 4, reading.CurrentValue);
        AddNVarCharParam(cmd, "@RawPayload", -1, reading.RawPayload);

        var readingIdParam = AddOutputParam(cmd, "@ReadingId", SqlDbType.BigInt);
        var statusParam = AddVarCharOutputParam(cmd, "@ProcessStatus", 30);
        var returnParam = AddReturnValueParam(cmd);

        await cmd.ExecuteNonQueryAsync(cancellationToken);

        long? readingId = readingIdParam.Value == DBNull.Value ? null : Convert.ToInt64(readingIdParam.Value);
        string status = statusParam.Value == DBNull.Value ? "UNKNOWN" : (string)statusParam.Value;
        int returnCode = returnParam.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParam.Value);

        return new ReadingUpsertResult(readingId, status, returnCode);
    }

    private async Task<ConsumptionDeltaResult> ExecuteCalculateConsumptionDeltaAsync(
        SqlConnection conn,
        SqlTransaction? tx,
        long readingId,
        Guid? runId,
        decimal highVarianceThreshold,
        CancellationToken cancellationToken)
    {
        await using var cmd = CreateStoredProcCommand("Assignment3.usp_CalculateConsumptionDelta", conn, tx);

        AddParam(cmd, "@ReadingId", SqlDbType.BigInt, readingId);
        AddParam(cmd, "@RunId", SqlDbType.UniqueIdentifier, runId);
        AddDecimalParam(cmd, "@HighVarianceThreshold", 18, 4, highVarianceThreshold);

        var deltaParam = AddDecimalOutputParam(cmd, "@ConsumptionDelta", 18, 4);
        var billedParam = AddDecimalOutputParam(cmd, "@BilledAmount", 18, 2);
        var anomalousParam = AddOutputParam(cmd, "@IsAnomalous", SqlDbType.Bit);
        var returnParam = AddReturnValueParam(cmd);

        await cmd.ExecuteNonQueryAsync(cancellationToken);

        decimal delta = deltaParam.Value == DBNull.Value ? 0m : Convert.ToDecimal(deltaParam.Value);
        decimal billed = billedParam.Value == DBNull.Value ? 0m : Convert.ToDecimal(billedParam.Value);
        bool isAnomalous = anomalousParam.Value != DBNull.Value && Convert.ToBoolean(anomalousParam.Value);
        int returnCode = returnParam.Value == DBNull.Value ? 0 : Convert.ToInt32(returnParam.Value);

        return new ConsumptionDeltaResult(delta, billed, isAnomalous, returnCode);
    }

    private SqlCommand CreateStoredProcCommand(string procedureName, SqlConnection conn, SqlTransaction? tx = null) =>
        new(procedureName, conn, tx)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _commandTimeoutSeconds
        };

    private static void AddParam(SqlCommand cmd, string name, SqlDbType dbType, object? value) =>
        cmd.Parameters.Add(new SqlParameter(name, dbType) { Value = value ?? DBNull.Value });

    private static void AddVarCharParam(SqlCommand cmd, string name, int size, string? value) =>
        cmd.Parameters.Add(new SqlParameter(name, SqlDbType.VarChar, size) { Value = (object?)value ?? DBNull.Value });

    private static void AddNVarCharParam(SqlCommand cmd, string name, int size, string? value) =>
        cmd.Parameters.Add(new SqlParameter(name, SqlDbType.NVarChar, size) { Value = (object?)value ?? DBNull.Value });

    private static void AddDateTime2Param(SqlCommand cmd, string name, DateTime? value) =>
        cmd.Parameters.Add(new SqlParameter(name, SqlDbType.DateTime2)
        {
            Scale = 3,
            Value = value.HasValue ? value.Value : DBNull.Value
        });

    private static void AddDecimalParam(SqlCommand cmd, string name, byte precision, byte scale, decimal? value) =>
        cmd.Parameters.Add(new SqlParameter(name, SqlDbType.Decimal)
        {
            Precision = precision,
            Scale = scale,
            Value = value.HasValue ? value.Value : DBNull.Value
        });

    private static SqlParameter AddOutputParam(SqlCommand cmd, string name, SqlDbType dbType) =>
        cmd.Parameters.Add(new SqlParameter(name, dbType) { Direction = ParameterDirection.Output });

    private static SqlParameter AddVarCharOutputParam(SqlCommand cmd, string name, int size) =>
        cmd.Parameters.Add(new SqlParameter(name, SqlDbType.VarChar, size) { Direction = ParameterDirection.Output });

    private static SqlParameter AddDecimalOutputParam(SqlCommand cmd, string name, byte precision, byte scale) =>
        cmd.Parameters.Add(new SqlParameter(name, SqlDbType.Decimal)
        {
            Precision = precision,
            Scale = scale,
            Direction = ParameterDirection.Output
        });

    private static SqlParameter AddReturnValueParam(SqlCommand cmd) =>
        cmd.Parameters.Add(new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue });

    private static async Task SafeRollbackAsync(SqlTransaction tx, CancellationToken cancellationToken)
    {
        try
        {
            // XACT_ABORT ON inside stored procedures can already roll back the server transaction.
            if (tx.Connection is not null)
                await tx.RollbackAsync(cancellationToken);
        }
        catch (InvalidOperationException)
        {
            // Transaction already completed/rolled back on SQL Server side.
        }
    }

    private static string? GetNullableString(SqlDataReader r, int ordinal) =>
        r.IsDBNull(ordinal) ? null : r.GetString(ordinal);

    private static decimal? GetNullableDecimal(SqlDataReader r, int ordinal) =>
        r.IsDBNull(ordinal) ? null : r.GetDecimal(ordinal);

    private static DateTime? GetNullableDateTime(SqlDataReader r, int ordinal) =>
        r.IsDBNull(ordinal) ? null : r.GetDateTime(ordinal);

    private static Guid? GetNullableGuid(SqlDataReader r, int ordinal) =>
        r.IsDBNull(ordinal) ? null : r.GetGuid(ordinal);
}
