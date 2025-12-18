using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Moq;
using Tests.Types;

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

}