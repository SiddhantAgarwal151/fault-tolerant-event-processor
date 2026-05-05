using System.Text;
using System.Text.Json;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var apiBase = "http://localhost:5000/api/events/ingest";
var httpClient = new HttpClient();
var rng = new Random();

var eventTypes = new[] { "transaction", "sensor_reading", "log_entry", "INVALID_TYPE" };
var sources = new[] { "service-a", "service-b", "sensor-01", "sensor-02" };

Log.Information("Starting event simulator. Sending 20 events...\n");

for (int i = 1; i <= 20; i++)
{
    var eventObj = GenerateEvent(i, rng, eventTypes, sources);
    var json = JsonSerializer.Serialize(eventObj);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    try
    {
        var response = await httpClient.PostAsync(apiBase, content);
        Log.Information("Event {I}: {Status} — {Json}", i, response.StatusCode, json);
    }
    catch (Exception ex)
    {
        Log.Error("Event {I} failed to send: {Message}", i, ex.Message);
    }

    await Task.Delay(300);
}

Log.Information("\nSimulation complete.");

static object GenerateEvent(int i, Random rng, string[] eventTypes, string[] sources)
{
    // Inject faults on specific events
    return i switch
    {
        3  => new { EventId = (string?)null, EventType = "transaction", Source = "service-a", Amount = 50.0m, Timestamp = DateTime.UtcNow, Payload = "missing event id" },
        6  => new { EventId = $"EVT-{i:D4}", EventType = "INVALID_TYPE", Source = "service-b", Amount = 99.0m, Timestamp = DateTime.UtcNow, Payload = "bad type" },
        9  => new { EventId = $"EVT-{i:D4}", EventType = "transaction", Source = "service-a", Amount = -500.0m, Timestamp = DateTime.UtcNow, Payload = "negative amount" },
        12 => new { EventId = $"EVT-{i:D4}", EventType = "sensor_reading", Source = (string?)null, Amount = 10.5m, Timestamp = DateTime.UtcNow, Payload = "missing source" },
        15 => new { EventId = "EVT-0001", EventType = "transaction", Source = "service-a", Amount = 25.0m, Timestamp = DateTime.UtcNow, Payload = "duplicate of event 1" },
        _  => new
        {
            EventId   = $"EVT-{i:D4}",
            EventType = eventTypes[rng.Next(3)], // only valid types
            Source    = sources[rng.Next(sources.Length)],
            Amount    = Math.Round((decimal)(rng.NextDouble() * 1000), 2),
            Timestamp = DateTime.UtcNow,
            Payload   = $"auto-generated event {i}"
        }
    };
}
