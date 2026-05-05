using EventProcessor.Core.Interfaces;
using EventProcessor.Core.Models;

namespace EventProcessor.Infrastructure.Validation;

public class EventValidator : IEventValidator
{
    private static readonly HashSet<string> ValidEventTypes = new()
    {
        "transaction", "sensor_reading", "log_entry"
    };

    public ValidationResult Validate(IncomingEvent e)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(e.EventId))
            errors.Add("Missing required field: EventId");

        if (string.IsNullOrWhiteSpace(e.EventType))
            errors.Add("Missing required field: EventType");
        else if (!ValidEventTypes.Contains(e.EventType.ToLower()))
            errors.Add($"Invalid EventType '{e.EventType}'. Must be one of: {string.Join(", ", ValidEventTypes)}");

        if (string.IsNullOrWhiteSpace(e.Source))
            errors.Add("Missing required field: Source");

        if (e.Timestamp == null)
            errors.Add("Missing required field: Timestamp");
        else if (e.Timestamp > DateTime.UtcNow.AddMinutes(5))
            errors.Add("Timestamp cannot be in the future");

        if (e.Amount == null)
            errors.Add("Missing required field: Amount");
        else if (e.Amount < 0)
            errors.Add("Amount cannot be negative");

        return errors.Count == 0
            ? ValidationResult.Success()
            : ValidationResult.Failure(errors);
    }
}
