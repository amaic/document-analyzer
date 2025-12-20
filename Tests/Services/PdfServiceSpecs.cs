using System.Reflection;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Services;
using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.ColorSpaces;

namespace Tests.Services
{
    public class PdfServiceSpecs
    {
        [Fact]
        public async Task PdfToPng_ShouldSucceed()
        {
            // Arrange
            var (loggerMock, _) = TestHelpers.CreateLoggerMock<PdfService>();

            using var input = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tests.Resources.sample.pdf") ?? throw new InvalidDataException();
            var output = new MemoryStream();

            // Act
            IPdfService pdfService = new PdfService(
                loggerMock.Object
            );

            var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(3));

            await pdfService.PdfToPng(input, output, cancellationTokenSource.Token);

            // Assert
            output.Seek(0, SeekOrigin.Begin);
            var image = await Image.LoadAsync(output, cancellationTokenSource.Token);

            image.Should().NotBeNull();
            image.Height.Should().Be(3508);
            image.Width.Should().Be(2479);
        }
    }
}