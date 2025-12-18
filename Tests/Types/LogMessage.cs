using Microsoft.Extensions.Logging;

namespace Tests.Types
{
    public class LogMessage(LogLevel logLevel, EventId eventId, object source, Exception? exception, string message)
    {
        public LogLevel LogLevel { get; init; } = logLevel;
        public EventId EventId { get; init; } = eventId;
        public object Source { get; init; } = source;
        public Exception? Exception { get; init; } = exception;
        public string Message { get; init; } = message;

    }
}