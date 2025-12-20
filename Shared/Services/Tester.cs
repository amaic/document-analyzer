using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using ImageMagick;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenAI.Chat;

namespace De.Amaic.Shared.Services
{
    public static class Tester
    {
        public static async Task RunTest1(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            // var chatClient = serviceProvider.GetRequiredService<ChatClient>();
            var appOptions = serviceProvider.GetRequiredService<IOptions<AppOptions>>().Value;
            var pdfService = serviceProvider.GetRequiredService<IPdfService>();
            var openAIService = serviceProvider.GetRequiredService<IOpenAIService>();

            var sourceFilePath = Path.Combine(appOptions.SourceDir, appOptions.FileFilter);

            var pngFilePath = await pdfService.PdfToPng(sourceFilePath, appOptions.WorkingDir, cancellationToken);
            var input = new FileStream(pngFilePath, FileMode.Open, FileAccess.Read);
            var output = new MemoryStream();
            await openAIService.PngToMarkdown(input, output, cancellationToken);

            // var response = await chatClient.CompleteChatAsync("Wie geht es Dir?");

            // var content = response.Value.Content;
            // Console.WriteLine(content[0].Text);


        }

        // public static void ConvertPdfToPng(string pdfPath, string outputPath)
        // {

        //     var settings = new MagickReadSettings
        //     {
        //         Density = new Density(300), // DPI for quality
        //     };

        //     using var images = new MagickImageCollection();
        //     images.Read(pdfPath, settings);

        //     // Convert each page
        //     for (int i = 0; i < images.Count; i++)
        //     {
        //         images[i].Alpha(AlphaOption.Remove);
        //         images[i].Write($"{outputPath}/page-{i + 1}.png");
        //     }
        // }
    }
}