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
        IHostApplicationLifetime appLifetime
    ) : IDocumentAnalyzer
    {
        public const string ProcessedSourceFiles_FileName = "processed_source_files.lst";
        public const string ProcessedPngFiles_FileName = "processed_png_files.lst";

        public async Task AnalyseDocument(CancellationToken cancellationToken)
        {
            logger.LogInformation("Document analysis started at: {time}", DateTimeOffset.Now);

            var options = appOptions.Value;

            var processedSourceFiles_FilePath = Path.Combine(options.WorkingDir, ProcessedSourceFiles_FileName);
            var processedSourceFiles =
                File.Exists(processedSourceFiles_FilePath)
                ? await File.ReadLinesAsync(processedSourceFiles_FilePath, cancellationToken).ToHashSetAsync(cancellationToken: cancellationToken)
                : [];

            var processedPngFiles_FilePath = Path.Combine(options.WorkingDir, ProcessedPngFiles_FileName);
            var processedPngFiles =
                File.Exists(processedPngFiles_FilePath)
                ? await File.ReadLinesAsync(processedPngFiles_FilePath, cancellationToken).ToHashSetAsync(cancellationToken: cancellationToken)
                : [];

            var sourceFilePaths = Directory.GetFiles(options.SourceDir, options.FileFilter);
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

                var pngFilePaths = await pdfGeneratorService.PdfToPng(sourceFilePath, options.WorkingDir, cancellationToken);
                var markdownFilePaths = new List<string>();
                foreach (var pngFilePath in pngFilePaths)
                {
                    if (processedPngFiles.Contains(pngFilePath))
                    {
                        logger.LogInformation("PNG file already processed: {file}", pngFilePath);

                        markdownFilePaths.Add(MarkdownGeneratorService.CreateFilePath(options.WorkingDir, pngFilePath));
                        continue;
                    }

                    logger.LogInformation("Processing PNG file: {file}", pngFilePath);

                    var markdownFilePath = await markdownGeneratorService.PngToMarkdown(pngFilePath, options.WorkingDir, cancellationToken);
                    markdownFilePaths.Add(markdownFilePath);

                    logger.LogInformation("Generated markdown file: {file}", markdownFilePath);

                    processedPngFiles.Add(pngFilePath);
                    await File.AppendAllLinesAsync(processedPngFiles_FilePath, [pngFilePath], cancellationToken);
                }

                var combinedMarkdownFilePath = Path.Combine(options.OutputDir, $"{Path.GetFileNameWithoutExtension(sourceFilePath)}.md");
                await using (var outputStream = File.Create(combinedMarkdownFilePath))
                {
                    foreach (var markdownFilePath in markdownFilePaths)
                    {
                        await using var inputStream = File.OpenRead(markdownFilePath);
                        await inputStream.CopyToAsync(outputStream, cancellationToken);
                        await outputStream.WriteAsync("\n"u8.ToArray(), cancellationToken);
                    }
                }

                processedSourceFiles.Add(sourceFilePath);
                await File.AppendAllLinesAsync(processedSourceFiles_FilePath, [sourceFilePath], cancellationToken);
            }

            appLifetime.StopApplication();
        }
    }
}