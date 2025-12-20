using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace De.Amaic.Shared.Services
{
    public static class Tester
    {
        public static async Task RunTest1(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            var appOptions = serviceProvider.GetRequiredService<IOptions<AppOptions>>().Value;
            var pdfService = serviceProvider.GetRequiredService<IPdfService>();
            var openAIService = serviceProvider.GetRequiredService<IOpenAIService>();

            var sourceFilePath = Path.Combine(appOptions.SourceDir, appOptions.FileFilter);

            var pngFilePath = await pdfService.PdfToPng(sourceFilePath, appOptions.WorkingDir, cancellationToken);
            var mdFilePath = await openAIService.PngToMarkdown(pngFilePath, appOptions.WorkingDir, cancellationToken);


        }
    }
}