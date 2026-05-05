namespace EventProcessor.Core.Models;

public class IncomingEvent
{
    public string? EventId { get; set; }
    public string? EventType { get; set; }
    public string? Source { get; set; }
    public decimal? Amount { get; set; }
    public DateTime? Timestamp { get; set; }
    public string? Payload { get; set; }
}
