using System.Reflection;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Services;
using FluentAssertions;
using SixLabors.ImageSharp;

namespace Tests.Services
{
    public class PdfGeneratorServiceSpecs
    {
        [Fact]
        public async Task PdfToPng_ShouldSucceed()
        {
            // Arrange
            var (loggerMock, _) = TestHelpers.CreateLoggerMock<PdfProcessingService>();

            using var input = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tests.Resources.sample.pdf") ?? throw new InvalidDataException();
            
            var outputs = new List<MemoryStream>();
            Stream getNewOutput(int pageNumber)
            {
                var output = new MemoryStream();
                outputs.Add(output);
                return output;
            }            

            // Act
            IPdfProcessingService pdfGeneratorService = new PdfProcessingService(
                loggerMock.Object
            );

            var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(3));

            await pdfGeneratorService.PdfToPng(input, getNewOutput, cancellationTokenSource.Token);

            // Assert
            outputs.Should().HaveCount(1);
            outputs[0].Seek(0, SeekOrigin.Begin);
            var image = await Image.LoadAsync(outputs[0], cancellationTokenSource.Token);

            image.Should().NotBeNull();
            image.Height.Should().Be(3508);
            image.Width.Should().Be(2479);
        }
    }
}