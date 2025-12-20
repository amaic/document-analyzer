using De.Amaic.Shared.Interfaces;
using ImageMagick;
using Microsoft.Extensions.Logging;

namespace De.Amaic.Shared.Services
{
    public class PdfService(
        ILogger<PdfService> logger
    ) : IPdfService
    {
        public async Task<string> PdfToPng(string pdfFilePath, string outputDirPath, CancellationToken cancellationToken)
        {
            if (File.Exists(pdfFilePath) == false) throw new FileNotFoundException(pdfFilePath);
            if (Directory.Exists(outputDirPath) == false) throw new DirectoryNotFoundException(outputDirPath);

            var outputFilePath = Path.Combine(
                outputDirPath,
                Path.GetFileNameWithoutExtension(pdfFilePath) + ".png"
            );

            using var input = new FileStream(pdfFilePath, FileMode.Open, FileAccess.Read);
            using var output = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write);

            await PdfToPng(input, output, cancellationToken);

            return outputFilePath;
        }

        public async Task PdfToPng(Stream input, Stream output, CancellationToken cancellationToken)
        {
#pragma warning disable CA1873 // Avoid potentially expensive logging
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(PdfToPng));
#pragma warning restore CA1873 // Avoid potentially expensive logging

            using var activity = Globals.TracerProviderSource_Pdf.StartActivity(nameof(PdfToPng));

            using var images = new MagickImageCollection();
            await images.ReadAsync(
                input,
                new MagickReadSettings
                {
                    Format = MagickFormat.Pdf,
                    Density = new Density(300)
                },
                cancellationToken
            );

            for (int i = 0; i < images.Count; i++)
            {
                images[i].Alpha(AlphaOption.Remove);
                await images[i].WriteAsync(output, MagickFormat.Png, cancellationToken);
            }
        }
    }
}