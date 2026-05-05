using EventProcessor.Core.Interfaces;
using EventProcessor.Core.Models;
using Serilog;

namespace EventProcessor.Infrastructure.Services;

public class EventProcessingService : IEventProcessingService
{
    private readonly IEventValidator _validator;
    private readonly IEventRepository _repository;
    private const int MaxRetries = 3;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);

    public EventProcessingService(IEventValidator validator, IEventRepository repository)
    {
        _validator = validator;
        _repository = repository;
    }

    public async Task ProcessEventAsync(IncomingEvent incoming)
    {
        Log.Information("Received event {EventId} of type {EventType}", incoming.EventId, incoming.EventType);

        // Validate
        var validation = _validator.Validate(incoming);
        if (!validation.IsValid)
        {
            Log.Warning("Validation failed for event {EventId}: {Errors}",
                incoming.EventId, string.Join("; ", validation.Errors));

            await SaveFailedEventAsync(incoming, string.Join("; ", validation.Errors));
            return;
        }

        // Duplicate check
        if (!string.IsNullOrEmpty(incoming.EventId) && await _repository.EventExistsAsync(incoming.EventId))
        {
            Log.Warning("Duplicate event detected: {EventId}", incoming.EventId);
            await SaveFailedEventAsync(incoming, "Duplicate event ID");
            return;
        }

        // Process with retry
        await ProcessWithRetryAsync(incoming);
    }

    private async Task ProcessWithRetryAsync(IncomingEvent incoming)
    {
        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                var processed = new ProcessedEvent
                {
                    EventId   = incoming.EventId!,
                    EventType = incoming.EventType!,
                    Source    = incoming.Source!,
                    Amount    = incoming.Amount!.Value,
                    Timestamp = incoming.Timestamp!.Value,
                    Payload   = incoming.Payload ?? string.Empty,
                    ProcessedAt = DateTime.UtcNow
                };

                await _repository.SaveProcessedEventAsync(processed);
                Log.Information("Successfully processed event {EventId} on attempt {Attempt}", incoming.EventId, attempt);
                return;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Attempt {Attempt}/{Max} failed for event {EventId}", attempt, MaxRetries, incoming.EventId);

                if (attempt < MaxRetries)
                    await Task.Delay(RetryDelay * attempt); // exponential backoff
            }
        }

        // All retries exhausted
        Log.Error("All {Max} retry attempts exhausted for event {EventId}", MaxRetries, incoming.EventId);
        await SaveFailedEventAsync(incoming, $"Processing failed after {MaxRetries} attempts", MaxRetries);
    }

    private async Task SaveFailedEventAsync(IncomingEvent incoming, string reason, int retryCount = 0)
    {
        var failed = new FailedEvent
        {
            EventId       = incoming.EventId,
            RawPayload    = System.Text.Json.JsonSerializer.Serialize(incoming),
            FailureReason = reason,
            RetryCount    = retryCount,
            FailedAt      = DateTime.UtcNow,
            Resolved      = false
        };

        await _repository.SaveFailedEventAsync(failed);
    }
}
