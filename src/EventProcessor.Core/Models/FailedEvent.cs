namespace EventProcessor.Core.Models;

public class FailedEvent
{
    public int Id { get; set; }
    public string? EventId { get; set; }
    public string? RawPayload { get; set; }
    public string FailureReason { get; set; } = string.Empty;
    public int RetryCount { get; set; }
    public DateTime FailedAt { get; set; }
    public bool Resolved { get; set; }
}
