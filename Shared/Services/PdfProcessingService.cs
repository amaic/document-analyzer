using De.Amaic.Shared.Interfaces;
using ImageMagick;
using Microsoft.Extensions.Logging;

namespace De.Amaic.Shared.Services
{
    public class PdfProcessingService(
        ILogger<PdfProcessingService> logger
    ) : IPdfProcessingService
    {
        public static string CreateFilePath(string outputDirPath, string pdfFilePath, int pageNumber)
        => Path.Combine(
            outputDirPath,
            $"{Path.GetFileNameWithoutExtension(pdfFilePath)}_page{pageNumber}.png"
            );

        public async Task<string[]> PdfToPng(string pdfFilePath, string outputDirPath, CancellationToken cancellationToken)
        {
            if (File.Exists(pdfFilePath) == false) throw new FileNotFoundException(pdfFilePath);
            if (Directory.Exists(outputDirPath) == false) throw new DirectoryNotFoundException(outputDirPath);

            using var input = new FileStream(pdfFilePath, FileMode.Open, FileAccess.Read);

            var outputFilePaths = new List<string>();
            Stream getNewOutput(int pageNumber)
            {
                var outputFilePath = CreateFilePath(outputDirPath, pdfFilePath, pageNumber);

                outputFilePaths.Add(outputFilePath);
                return new FileStream(outputFilePath, FileMode.Create, FileAccess.Write);
            }

            await PdfToPng(input, getNewOutput, cancellationToken);

            return outputFilePaths.ToArray();
        }

        public async Task PdfToPng(Stream input, Func<int, Stream> getNewOutput, CancellationToken cancellationToken)
        {
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(PdfToPng));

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

            for (int index = 0; index < images.Count; index++)
            {
                var image = images[index];
                var output = getNewOutput(index + 1);

                image.Alpha(AlphaOption.Remove);
                await image.WriteAsync(output, MagickFormat.Png, cancellationToken);
            }
        }
    }
}