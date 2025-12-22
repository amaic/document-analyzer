using System.Text.Json;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace De.Amaic.Shared.Services
{
    public class DocumentAnalyzer(
        ILogger<DocumentAnalyzer> logger,
        IOptions<AppOptions> appOptions,
        IPdfService pdfService,
        IOpenAIService openAIService,
        IHostApplicationLifetime appLifetime
    ) : IDocumentAnalyzer
    {
        public const string ProcessedFilesRecordFileName = "processed_files.json";

        public async Task AnalyseDocument(CancellationToken cancellationToken)
        {
            logger.LogInformation("Document analysis started at: {time}", DateTimeOffset.Now);

            var options = appOptions.Value;

            var processedFilesRecordFilePath = Path.Combine(options.WorkingDir, ProcessedFilesRecordFileName);

            var processedFiles = new HashSet<string>();
            if (File.Exists(processedFilesRecordFilePath))
            {
                logger.LogInformation("Loading processed files record from: {file}", processedFilesRecordFilePath);
                processedFiles =
                    JsonSerializer.Deserialize<HashSet<string>>(await File.ReadAllTextAsync(processedFilesRecordFilePath, cancellationToken)) is HashSet<string> loadedProcessedFiles
                    ? loadedProcessedFiles :
                    [];
            }

            var filePaths = Directory.GetFiles(options.SourceDir, options.FileFilter);
            foreach (var filePath in filePaths)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    logger.LogInformation("Document analysis cancelled at: {time}", DateTimeOffset.Now);
                    break;
                }

                logger.LogInformation("Processing file: {file}", filePath);

                if (processedFiles.Contains(filePath))
                {
                    logger.LogInformation("File already processed: {file}", filePath);
                    continue;
                }

                var pngFilePaths = await pdfService.PdfToPng(filePath, options.WorkingDir, cancellationToken);
                var markdownFilePaths = new List<string>();
                foreach (var pngFilePath in pngFilePaths)
                {
                    logger.LogInformation("Processing PNG file: {file}", pngFilePath);

                    var markdownFilePath = await openAIService.PngToMarkdown(pngFilePath, options.WorkingDir, cancellationToken);
                    markdownFilePaths.Add(markdownFilePath);

                    logger.LogInformation("Generated markdown file: {file}", markdownFilePath);
                }

                var combinedMarkdownFilePath = Path.Combine(options.WorkingDir, $"{Path.GetFileNameWithoutExtension(filePath)}.md");
                await using (var outputStream = File.Create(combinedMarkdownFilePath))
                {
                    foreach (var markdownFilePath in markdownFilePaths)
                    {
                        await using var inputStream = File.OpenRead(markdownFilePath);
                        await inputStream.CopyToAsync(outputStream, cancellationToken);
                        await outputStream.WriteAsync("\n"u8.ToArray(), cancellationToken);
                    }
                }   

                processedFiles.Add(filePath);

                await File.WriteAllTextAsync(processedFilesRecordFilePath, JsonSerializer.Serialize(processedFiles), cancellationToken);
            }

            appLifetime.StopApplication();
        }
    }
}