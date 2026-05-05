using Dapper;
using EventProcessor.Core.Interfaces;
using EventProcessor.Core.Models;
using Npgsql;

namespace EventProcessor.Infrastructure.Persistence;

public class EventRepository : IEventRepository
{
    private readonly string _connectionString;

    public EventRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private NpgsqlConnection CreateConnection() => new(_connectionString);

    public async Task SaveProcessedEventAsync(ProcessedEvent e)
    {
        const string sql = """
            INSERT INTO processed_events (event_id, event_type, source, amount, timestamp, payload, processed_at)
            VALUES (@EventId, @EventType, @Source, @Amount, @Timestamp, @Payload, @ProcessedAt)
            """;

        using var conn = CreateConnection();
        await conn.ExecuteAsync(sql, e);
    }

    public async Task SaveFailedEventAsync(FailedEvent e)
    {
        const string sql = """
            INSERT INTO failed_events (event_id, raw_payload, failure_reason, retry_count, failed_at, resolved)
            VALUES (@EventId, @RawPayload, @FailureReason, @RetryCount, @FailedAt, @Resolved)
            """;

        using var conn = CreateConnection();
        await conn.ExecuteAsync(sql, e);
    }

    public async Task<IEnumerable<ProcessedEvent>> GetProcessedEventsAsync()
    {
        const string sql = "SELECT * FROM processed_events ORDER BY processed_at DESC";
        using var conn = CreateConnection();
        return await conn.QueryAsync<ProcessedEvent>(sql);
    }

    public async Task<IEnumerable<FailedEvent>> GetFailedEventsAsync()
    {
        const string sql = "SELECT * FROM failed_events ORDER BY failed_at DESC";
        using var conn = CreateConnection();
        return await conn.QueryAsync<FailedEvent>(sql);
    }

    public async Task<bool> EventExistsAsync(string eventId)
    {
        const string sql = "SELECT COUNT(1) FROM processed_events WHERE event_id = @EventId";
        using var conn = CreateConnection();
        var count = await conn.ExecuteScalarAsync<int>(sql, new { EventId = eventId });
        return count > 0;
    }

    public async Task IncrementRetryCountAsync(int failedEventId)
    {
        const string sql = "UPDATE failed_events SET retry_count = retry_count + 1 WHERE id = @Id";
        using var conn = CreateConnection();
        await conn.ExecuteAsync(sql, new { Id = failedEventId });
    }
}
