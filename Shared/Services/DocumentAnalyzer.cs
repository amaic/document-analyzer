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
        IPdfGeneratorService pdfGeneratorService,
        IMarkdownGeneratorService markdownGeneratorService,
        IInformationExtractionService informationExtractionService,
        IHostApplicationLifetime appLifetime
    ) : IDocumentAnalyzer
    {
        public const string ProcessedSourceFiles_FileName = "processed_source_files.lst";
        public const string ProcessedPngFiles_FileName = "processed_png_files.lst";

        public async Task AnalyseDocuments(CancellationToken cancellationToken)
        {
            logger.LogInformation("Document analysis started.");

            await ConvertPdfToMarkdown(appOptions.Value, cancellationToken);

            await ExtractInformationFromMarkdown(appOptions.Value, cancellationToken);

            appLifetime.StopApplication();
        }

        private async Task ConvertPdfToMarkdown(AppOptions appOptions, CancellationToken cancellationToken)
        {
            if (appOptions.ConvertPdfToMarkdown == false)
            {
                logger.LogInformation("Converting PDF to Markdown disabled.");
                return;
            }

            logger.LogInformation("Converting PDF to Markdown started.");

            var processedSourceFiles_FilePath = Path.Combine(appOptions.WorkingDir, ProcessedSourceFiles_FileName);
            var processedSourceFiles =
                File.Exists(processedSourceFiles_FilePath)
                ? await File.ReadLinesAsync(processedSourceFiles_FilePath, cancellationToken).ToHashSetAsync(cancellationToken: cancellationToken)
                : [];

            var sourceFilePaths = Directory.GetFiles(appOptions.SourceDir, appOptions.FileFilter);
            foreach (var sourceFilePath in sourceFilePaths)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    logger.LogInformation("Document analysis cancelled at: {time}", DateTimeOffset.Now);
                    break;
                }

                if (processedSourceFiles.Contains(sourceFilePath))
                {
                    logger.LogInformation("Source file already processed: {file}", sourceFilePath);
                    continue;
                }

                logger.LogInformation("Processing source file: {file}", sourceFilePath);

                var pngFilePaths = await pdfGeneratorService.PdfToPng(sourceFilePath, appOptions.WorkingDir, cancellationToken);
                var markdownFilePaths = new List<string>();
                foreach (var pngFilePath in pngFilePaths)
                {
                    logger.LogInformation("Processing PNG file: {file}", pngFilePath);

                    var markdownFilePath = await markdownGeneratorService.PngToMarkdown(pngFilePath, appOptions.WorkingDir, cancellationToken);
                    markdownFilePaths.Add(markdownFilePath);

                    logger.LogInformation("Generated markdown file: {file}", markdownFilePath);
                }

                var combinedMarkdownFilePath = Path.Combine(appOptions.OutputDir, $"{Path.GetFileNameWithoutExtension(sourceFilePath)}.md");
                await using (var outputStream = File.Create(combinedMarkdownFilePath))
                {
                    foreach (var markdownFilePath in markdownFilePaths)
                    {
                        await using var inputStream = File.OpenRead(markdownFilePath);
                        await inputStream.CopyToAsync(outputStream, cancellationToken);
                        await outputStream.WriteAsync("\n"u8.ToArray(), cancellationToken);
                    }
                }

                logger.LogInformation("Generated combined markdown file: {file}", combinedMarkdownFilePath);

                processedSourceFiles.Add(sourceFilePath);
                await File.AppendAllLinesAsync(processedSourceFiles_FilePath, [sourceFilePath], cancellationToken);
            }
        }

        private async Task ExtractInformationFromMarkdown(AppOptions appOptions, CancellationToken cancellationToken)
        {
            if (appOptions.ExtractInformationFromMarkdown == false)
            {
                logger.LogInformation("Extracting information from Markdown disabled.");
                return;
            }

            logger.LogInformation("Extracting information from Markdown started.");


        }
    }
}