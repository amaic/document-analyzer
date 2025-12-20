using System.Text;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;


namespace De.Amaic.Shared.Services
{
    public class OpenAIService(
        ILogger<OpenAIService> logger,
        IOptions<ChatClientOptions> chatClientOptions,
        IChatClient chatClient
    ) : IOpenAIService
    {
        public async Task<string> PngToMarkdown(string pngFilePath, string outputDirPath, CancellationToken cancellationToken)
        {
            if (File.Exists(pngFilePath) == false) throw new FileNotFoundException(pngFilePath);
            if (Directory.Exists(outputDirPath) == false) throw new DirectoryNotFoundException(outputDirPath);

            var outputFilePath = Path.Combine(
                outputDirPath,
                Path.GetFileNameWithoutExtension(pngFilePath) + ".md"
            );

            using var input = new FileStream(pngFilePath, FileMode.Open, FileAccess.Read);
            using var output = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write);

            await PngToMarkdown(input, output, cancellationToken);

            return outputFilePath;            
        }

        public async Task PngToMarkdown(Stream input, Stream output, CancellationToken cancellationToken)
        {
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(PngToMarkdown));

            var chatMessage = new ChatMessage(
                ChatRole.User,
                chatClientOptions.Value.ConvertPngToMarkdownPrompt
                );

            using var inputData = new MemoryStream();
            await input.CopyToAsync(inputData, cancellationToken);
            inputData.Seek(0, SeekOrigin.Begin);

            chatMessage.Contents.Add(new DataContent(inputData.ToArray(), "image/png"));

            var chatResponse = await chatClient.GetResponseAsync(chatMessage, cancellationToken: cancellationToken);

            await output.WriteAsync(Encoding.UTF8.GetBytes(chatResponse.Text), cancellationToken);
        }
    }
}