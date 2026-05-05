using EventProcessor.Core.Models;

namespace EventProcessor.Core.Interfaces;

public interface IEventValidator
{
    ValidationResult Validate(IncomingEvent incomingEvent);
}

public interface IEventRepository
{
    Task SaveProcessedEventAsync(ProcessedEvent processedEvent);
    Task SaveFailedEventAsync(FailedEvent failedEvent);
    Task<IEnumerable<ProcessedEvent>> GetProcessedEventsAsync();
    Task<IEnumerable<FailedEvent>> GetFailedEventsAsync();
    Task<bool> EventExistsAsync(string eventId);
    Task IncrementRetryCountAsync(int failedEventId);
}

public interface IEventProcessingService
{
    Task ProcessEventAsync(IncomingEvent incomingEvent);
}
