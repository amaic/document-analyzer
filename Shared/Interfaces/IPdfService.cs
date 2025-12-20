namespace De.Amaic.Shared.Interfaces
{
    public interface IPdfService
    {
        Task PdfToPng(string pdfFilePath, string outputDirPath, CancellationToken cancellationToken);

        Task PdfToPng(Stream input, Stream output, CancellationToken cancellationToken);
    }
}