using System.Reflection;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using De.Amaic.Shared.Services;
using FluentAssertions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Moq;
using SixLabors.ImageSharp;

namespace Tests.Services
{
    public class OpenAIServiceSpecs
    {
        [Fact]
        public async Task PngToMarkdown_ShouldSucceed()
        {
            // Arrange
            var (loggerMock, _) = TestHelpers.CreateLoggerMock<OpenAIService>();

            // var chatClientOptionsMock = new Mock<IOptions<ChatClientOptions>>();
            // chatClientOptionsMock
            // .Setup(x => x.Value)
            // .Returns(new ChatClientOptions());

            var chatClientMock = new Mock<IChatClient>();
            chatClientMock
            .Setup(x => x.GetResponseAsync(It.IsAny<IEnumerable<ChatMessage>>(), It.IsAny<ChatOptions?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "answer"))));

            using var input = new MemoryStream();
            var output = new MemoryStream();

            // Act
            IOpenAIService openAIService = new OpenAIService(
                loggerMock.Object,
                // chatClientOptionsMock.Object,
                chatClientMock.Object
            );

            var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(3));

            await openAIService.PngToMarkdown(input, output, cancellationTokenSource.Token);

            // Assert
            output.Length.Should().Be(6);
            output.Seek(0, SeekOrigin.Begin);
            var reader = new StreamReader(output);
            var content = await reader.ReadToEndAsync(cancellationTokenSource.Token);
            content.Should().Be("answer");
        }
    }
}