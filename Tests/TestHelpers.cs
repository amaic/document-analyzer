using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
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


        public delegate HttpResponseMessage SendMockDelegate(HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken);
        public static Mock<IHttpClientFactory> CreateHttpClientFactoryMock(
            string httpClientName,
            SendMockDelegate sendMock
        )
        {
            var httpClientHandlerMock = new Mock<HttpMessageHandler>();

            httpClientHandlerMock.Protected()
                .Setup<HttpResponseMessage>("Send", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .Returns<HttpRequestMessage, CancellationToken>(
                    (r, c) => sendMock(r, c)
                    );
            httpClientHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .Returns<HttpRequestMessage, CancellationToken>(
                    (r, c) => Task.FromResult(sendMock(r, c))
                    );

            var httpClient = new HttpClient(httpClientHandlerMock.Object)
            {
                BaseAddress = new Uri("http://test")
            };

            var httpClientFactoryMock = new Mock<IHttpClientFactory>();
            httpClientFactoryMock
                .Setup(x => x.CreateClient(It.Is<string>(s => s == httpClientName)))
                .Returns(httpClient);

            return httpClientFactoryMock;
        }
    }

}