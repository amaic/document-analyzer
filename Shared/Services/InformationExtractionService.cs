using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using De.Amaic.Shared.DocumentModels;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace De.Amaic.Shared.Services
{
    public partial class InformationExtractionService(
        ILogger<InformationExtractionService> logger,
        IOptions<OpenAIOptions> openAIOptionsWrapper,
        IGuidProvider guidProvider,
        [FromKeyedServices(Globals.ChatClientKey_InformationExtraction)] IChatClient chatClient
    ) : IInformationExtractionService
    {
        public static string GetDocumentName(string markdownFilePath)
        => Path.GetFileNameWithoutExtension(markdownFilePath);

        public static string CreateFilePath(string outputDirPath, string markdownFilePath)
        => Path.Combine(
            outputDirPath,
            GetDocumentName(markdownFilePath) + ".json"
            );

        public async Task<string> ExtractInformationFromMarkdown(string markdownFilePath, string outputDirPath, CancellationToken cancellationToken)
        {
            if (File.Exists(markdownFilePath) == false) throw new FileNotFoundException(markdownFilePath);
            if (Directory.Exists(outputDirPath) == false) throw new DirectoryNotFoundException(outputDirPath);

            var outputFilePath = CreateFilePath(outputDirPath, markdownFilePath);
            var documentName = GetDocumentName(markdownFilePath);

            using var input = new FileStream(markdownFilePath, FileMode.Open, FileAccess.Read);
            using var output = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write);

            await ExtractInformationFromMarkdown(input, documentName, output, cancellationToken);

            return outputFilePath;
        }

        public async Task ExtractInformationFromMarkdown(Stream input, string documentName, Stream output, CancellationToken cancellationToken)
        {
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(ExtractInformationFromMarkdown));

            using var reader = new StreamReader(input, Encoding.UTF8, leaveOpen: true);
            var markdown = await reader.ReadToEndAsync(cancellationToken);

            var prompt = openAIOptionsWrapper.Value.InformationExtraction.Prompt;

            var message = new ChatMessage(ChatRole.User, $"{prompt}\n\nDOCUMENT CONTENT:\n\"{markdown}\"\n/no_think");

            var response = await chatClient.GetResponseAsync(message, cancellationToken: cancellationToken);

            var json = PrepareResponseText(response.Text, documentName);

            await output.WriteAsync(Encoding.UTF8.GetBytes(json), cancellationToken);
        }

        private string PrepareResponseText(string responseText, string documentName)
        {
            responseText = ThinkBlock().Replace(responseText, string.Empty).Trim();

            var match = MarkdownJsonCodeBlock().Match(responseText);
            if (match.Success)
            {
                responseText = match.Groups["json"].Value.Trim();
            }

            var document = JsonSerializer.Deserialize<DocumentModelBase>(responseText) ?? throw new InvalidCastException("Deserialized document is null");
            document.DocumentIdentifier = guidProvider.NewGuid();
            document.DocumentName = documentName;
            var json = JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = true });

            return json;
        }

        [GeneratedRegex("^<think>.*?<\\/think>\\s*", RegexOptions.Singleline)]
        private static partial Regex ThinkBlock();

        [GeneratedRegex("```(json|JSON)(?<json>.*?)```", RegexOptions.Singleline)]
        private static partial Regex MarkdownJsonCodeBlock();
    }
}