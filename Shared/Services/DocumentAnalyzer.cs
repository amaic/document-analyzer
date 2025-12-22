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
        public async Task AnalyseDocument(CancellationToken cancellationToken)
        {
            logger.LogInformation("Document analysis started at: {time}", DateTimeOffset.Now);

            var options = appOptions.Value;

            var files = Directory.GetFiles(options.SourceDir, options.FileFilter);
            foreach (var file in files)
            {
                var pngFilePaths = await pdfService.PdfToPng(file, options.WorkingDir, cancellationToken);
                foreach (var pngFilePath in pngFilePaths)
                {
                    var mdFilePath = await openAIService.PngToMarkdown(pngFilePath, options.WorkingDir, cancellationToken);
                }
            }

            appLifetime.StopApplication();
        }
    }
}