namespace EventProcessor.Core.Models;

public class ProcessedEvent
{
    public int Id { get; set; }
    public string EventId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Timestamp { get; set; }
    public string Payload { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
}
