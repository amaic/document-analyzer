namespace De.Amaic.Shared.Interfaces
{
    public interface IPdfService
    {
        /// <summary>
        /// Converts a PDF to a PNG.
        /// </summary>
        /// <param name="pdfFilePath">File path of PDF.</param>
        /// <param name="outputDirPath">Directory path where the PNG file should be saved. PNG filename is derived from the PDF filename.</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<string> PdfToPng(string pdfFilePath, string outputDirPath, CancellationToken cancellationToken);

        /// <summary>
        /// Converts a PDF to a PNG.
        /// </summary>
        /// <param name="input">The PDF byte stream.</param>
        /// <param name="output">Writes PNG data into this stream.</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task PdfToPng(Stream input, Stream output, CancellationToken cancellationToken);
    }
}