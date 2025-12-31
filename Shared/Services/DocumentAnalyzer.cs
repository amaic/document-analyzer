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
        public const string ProcessedMarkdownFiles_FileName = "processed_markdown_files.lst";

        public async Task AnalyzeDocuments(CancellationToken cancellationToken)
        {
            logger.LogInformation("Document analysis started.");

            try
            {
                await ConvertPdfToMarkdown(appOptions.Value, cancellationToken);

                await ExtractInformationFromMarkdown(appOptions.Value, cancellationToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Analyzing documents failed.");                
            }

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

            var sourceFilePaths = Directory.GetFiles(appOptions.InputDir, appOptions.FileFilter);
            foreach (var sourceFilePath in sourceFilePaths)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    logger.LogInformation("Converting PDF to Markdown cancelled.");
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

            var processedMarkdownFiles_FilePath = Path.Combine(appOptions.WorkingDir, ProcessedMarkdownFiles_FileName);
            var processedMarkdownFiles =
                File.Exists(processedMarkdownFiles_FilePath)
                ? await File.ReadLinesAsync(processedMarkdownFiles_FilePath, cancellationToken).ToHashSetAsync(cancellationToken: cancellationToken)
                : [];

            var markdownFilePaths = Directory.GetFiles(appOptions.OutputDir, "*.md");
            foreach (var markdownFilePath in markdownFilePaths)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    logger.LogInformation("Extracting information from Markdown cancelled.");
                    break;
                }

                if (processedMarkdownFiles.Contains(markdownFilePath))
                {
                    logger.LogInformation("Markdown file already processed: {file}", markdownFilePath);
                    continue;
                }

                logger.LogInformation("Processing markdown file: {file}", markdownFilePath);

                var informationFilePath = await informationExtractionService.ExtractInformationFromMarkdown(markdownFilePath, appOptions.OutputDir, cancellationToken);

                logger.LogInformation("Generated information file: {file}", informationFilePath);

                processedMarkdownFiles.Add(markdownFilePath);
                await File.AppendAllLinesAsync(processedMarkdownFiles_FilePath, [markdownFilePath], cancellationToken);
            }
        }
    
        public async Task AnalyszeDocuments_V2(CancellationToken cancellationToken)
        {
            logger.LogInformation("Document analysis V2 started.");

            try
            {
                // New implementation goes here
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Analyzing documents V2 failed.");                
            }

            appLifetime.StopApplication();
        }
    }
}