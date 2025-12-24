using System.Text;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace De.Amaic.Shared.Services
{
    public class InformationExtractionService(
        ILogger<InformationExtractionService> logger,
        IOptions<OpenAIOptions> openAIOptions,
        [FromKeyedServices(Globals.ChatClient_Key_InformationExtraction)] IChatClient chatClient
    ) : IInformationExtractionService
    {
        public static string CreateFilePath(string outputDirPath, string markdownFilePath)
        => Path.Combine(
            outputDirPath,
            Path.GetFileNameWithoutExtension(markdownFilePath) + ".json"
            );

        public async Task<string> ExtractInformationFromMarkdown(string markdownFilePath, string outputDirPath, CancellationToken cancellationToken)
        {
            if (File.Exists(markdownFilePath) == false) throw new FileNotFoundException(markdownFilePath);
            if (Directory.Exists(outputDirPath) == false) throw new DirectoryNotFoundException(outputDirPath);

            var outputFilePath = CreateFilePath(outputDirPath, markdownFilePath);

            using var input = new FileStream(markdownFilePath, FileMode.Open, FileAccess.Read);
            using var output = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write);

            await ExtractInformationFromMarkdown(input, output, cancellationToken);

            return outputFilePath;
        }

        public async Task ExtractInformationFromMarkdown(Stream input, Stream output, CancellationToken cancellationToken)
        {
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(ExtractInformationFromMarkdown));

            using var data = new MemoryStream();
            await input.CopyToAsync(data, cancellationToken);
            data.Seek(0, SeekOrigin.Begin);
            var markdown = new DataContent(data.ToArray(), "text/markdown");

            var prompt = new TextContent(openAIOptions.Value.InformationExtraction.Prompt);

            var message = new ChatMessage(ChatRole.User, [markdown, prompt]);

            var response = await chatClient.GetResponseAsync(message, cancellationToken: cancellationToken);

            await output.WriteAsync(Encoding.UTF8.GetBytes(response.Text), cancellationToken);
        }
    }
}