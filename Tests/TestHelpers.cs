using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests
{
    public static class TestHelpers
    {
        public static (Mock<ILogger<SOURCE>>, ConcurrentBag<LogMessage>) CreateLoggerMock<SOURCE>()
        {
            var logMessages = new ConcurrentBag<LogMessage>();
            var loggerMock = new Mock<ILogger<SOURCE>>();

            loggerMock
            .Setup(x => x.Log(It.IsAny<LogLevel>(), It.IsAny<EventId>(), It.IsAny<It.IsAnyType>(), It.IsAny<Exception?>(), It.IsAny<Func<It.IsAnyType, Exception?, string>>()))
            .Callback<LogLevel, EventId, object, Exception?, Delegate>((logLevel, eventId, state, exception, formatter) =>
            {
                var message = formatter.DynamicInvoke(state, exception);
                logMessages.Add(new(logLevel, eventId, state, exception, message?.ToString() ?? string.Empty));
            });

            return (loggerMock, logMessages);
        }
    }

    public class LogMessage(LogLevel logLevel, EventId eventId, object source, Exception? exception, string message)
    {
        public LogLevel LogLevel { get; init; } = logLevel;
        public EventId EventId { get; init; } = eventId;
        public object Source { get; init; } = source;
        public Exception? Exception { get; init; } = exception;
        public string Message { get; init; } = message;

    }
}