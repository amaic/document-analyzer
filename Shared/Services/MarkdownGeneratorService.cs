using System.Text;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace De.Amaic.Shared.Services
{
    public class MarkdownGeneratorService(
        ILogger<MarkdownGeneratorService> logger,
        IOptions<OpenAIOptions> openAiOptions,
        [FromKeyedServices(Globals.ChatClient_Key_Ocr)] IChatClient chatClient
    ) : IMarkdownGeneratorService
    {
        public static string CreateFilePath(string outputDirPath, string pngFilePath)
        => Path.Combine(
            outputDirPath,
            Path.GetFileNameWithoutExtension(pngFilePath) + ".md"
            );

        public async Task<string> PngToMarkdown(string pngFilePath, string outputDirPath, CancellationToken cancellationToken)
        {
            if (File.Exists(pngFilePath) == false) throw new FileNotFoundException(pngFilePath);
            if (Directory.Exists(outputDirPath) == false) throw new DirectoryNotFoundException(outputDirPath);

            var outputFilePath = CreateFilePath(outputDirPath, pngFilePath);

            using var input = new FileStream(pngFilePath, FileMode.Open, FileAccess.Read);
            using var output = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write);

            await PngToMarkdown(input, output, cancellationToken);

            return outputFilePath;
        }

        public async Task PngToMarkdown(Stream input, Stream output, CancellationToken cancellationToken)
        {
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(PngToMarkdown));

            var options = openAiOptions.Value;
            
            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, options.Ocr.SystemPrompt)
            };

            using var data = new MemoryStream();
            await input.CopyToAsync(data, cancellationToken);
            data.Seek(0, SeekOrigin.Begin);
            var content = new DataContent(data.ToArray(), "image/png");

            messages.Add(new(ChatRole.User, [content]));

            var response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

            await output.WriteAsync(Encoding.UTF8.GetBytes(response.Text), cancellationToken);
        }
    }
}