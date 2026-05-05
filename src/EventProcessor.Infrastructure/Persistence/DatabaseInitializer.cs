using Dapper;
using Npgsql;

namespace EventProcessor.Infrastructure.Persistence;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task InitializeAsync()
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS processed_events (
                id           SERIAL PRIMARY KEY,
                event_id     VARCHAR(100) NOT NULL UNIQUE,
                event_type   VARCHAR(50)  NOT NULL,
                source       VARCHAR(100) NOT NULL,
                amount       NUMERIC(18,2) NOT NULL,
                timestamp    TIMESTAMPTZ  NOT NULL,
                payload      TEXT,
                processed_at TIMESTAMPTZ  NOT NULL DEFAULT NOW()
            );

            CREATE TABLE IF NOT EXISTS failed_events (
                id             SERIAL PRIMARY KEY,
                event_id       VARCHAR(100),
                raw_payload    TEXT,
                failure_reason TEXT         NOT NULL,
                retry_count    INT          NOT NULL DEFAULT 0,
                failed_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
                resolved       BOOLEAN      NOT NULL DEFAULT FALSE
            );
            """;

        using var conn = new NpgsqlConnection(_connectionString);
        await conn.ExecuteAsync(sql);
    }
}
