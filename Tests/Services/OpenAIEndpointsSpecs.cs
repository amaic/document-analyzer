using System.Text;
using De.Amaic.Shared;
using De.Amaic.Shared.Services;
using FluentAssertions;
using Moq;
using Moq.Protected;

namespace Tests.Services
{
    public class OpenAIEndpointsSpecs
    {
        [Fact]
        public async Task GetModels_ShouldReturn_CorrectModelList()
        {
            // Arrange
            var (loggerMock, logMessages) = TestHelpers.CreateLoggerMock<OpenAIEndpoints>();

            var httpClientFactoryMock = TestHelpers.CreateHttpClientFactoryMock(
                Globals.HttpClientFactory_OpenAIClient,
                (request, _) =>
                {
                    if (request.RequestUri!.AbsoluteUri.EndsWith("/v1/models"))
                    {
                        var jsonResponse = """
                            {
                            "object": "list",
                            "data": [
                                {
                                "id": "model-id-0",
                                "object": "model",
                                "created": 1686935002,
                                "owned_by": "organization-owner"
                                },
                                {
                                "id": "model-id-1",
                                "object": "model",
                                "created": 1686935002,
                                "owned_by": "organization-owner",
                                },
                                {
                                "id": "model-id-2",
                                "object": "model",
                                "created": 1686935002,
                                "owned_by": "openai"
                                },
                            ]
                            }
                            """;

                        var responseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                        {
                            Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
                        };

                        return responseMessage;
                    }

                    return new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
                }
            );

            // var httpClientHandlerMock = new Mock<HttpMessageHandler>();
            // httpClientHandlerMock.Protected()
            //     .Setup<HttpResponseMessage>("Send", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            //     .Returns<HttpRequestMessage, CancellationToken>(
            //         (r, c) => sendFunc(r, c)
            //         );
            // httpClientHandlerMock.Protected()
            //     .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            //     .Returns<HttpRequestMessage, CancellationToken>(
            //         (r, c) => Task.FromResult(sendFunc(r, c))
            //         );

            // var httpClient = new HttpClient(httpClientHandlerMock.Object)
            // {
            //     BaseAddress = new Uri("http://test")
            // };

            // var httpClientFactoryMock = new Mock<IHttpClientFactory>();
            // httpClientFactoryMock
            //     .Setup(x => x.CreateClient(It.Is<string>(s => s == Globals.HttpClientFactory_OpenAIClient)))
            //     .Returns(httpClient);

            var openAIEndpoints = new OpenAIEndpoints(
                loggerMock.Object,
                httpClientFactoryMock.Object
            );

            // Act
            var models = await openAIEndpoints.GetModels();

            // Assert
            models.Should().NotBeNull();
            models.Object.Should().Be("list");

            models.Data.Should().HaveCount(3);

            models.Data[0].Id.Should().Be("model-id-0");
            models.Data[0].Object.Should().Be("model");
            models.Data[0].Created.Should().Be(1686935002);
            models.Data[0].OwnedBy.Should().Be("organization-owner");

            models.Data[1].Id.Should().Be("model-id-1");
            models.Data[1].Object.Should().Be("model");
            models.Data[1].Created.Should().Be(1686935002);
            models.Data[1].OwnedBy.Should().Be("organization-owner");

            models.Data[2].Id.Should().Be("model-id-2");
            models.Data[2].Object.Should().Be("model");
            models.Data[2].Created.Should().Be(1686935002);
            models.Data[2].OwnedBy.Should().Be("openai");
        }
    }
}