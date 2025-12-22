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

            var files = Directory.GetFiles(options.SourceDir, options.FileFilter);
            foreach (var file in files)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    logger.LogInformation("Document analysis cancelled at: {time}", DateTimeOffset.Now);
                    break;
                }

                logger.LogInformation("Processing file: {file}", file);

                if (processedFiles.Contains(file))
                {
                    logger.LogInformation("File already processed: {file}", file);
                    continue;
                }

                var pngFilePaths = await pdfService.PdfToPng(file, options.WorkingDir, cancellationToken);
                foreach (var pngFilePath in pngFilePaths)
                {
                    logger.LogInformation("Processing PNG file: {file}", pngFilePath);

                    var markdownFilePath = await openAIService.PngToMarkdown(pngFilePath, options.WorkingDir, cancellationToken);

                    logger.LogInformation("Generated markdown file: {file}", markdownFilePath);
                }

                processedFiles.Add(file);

                await File.WriteAllTextAsync(processedFilesRecordFilePath, JsonSerializer.Serialize(processedFiles), cancellationToken);
            }

            appLifetime.StopApplication();
        }
    }
}