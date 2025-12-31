namespace De.Amaic.Shared.Interfaces
{
    public interface IPdfProcessingService
    {
        /// <summary>
        /// Converts a PDF to a PNG.
        /// </summary>
        /// <param name="pdfFilePath">File path of PDF.</param>
        /// <param name="outputDirPath">Directory path where the PNG file should be saved. PNG filename is derived from the PDF filename.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Returns output file paths for each page.</returns>
        Task<string[]> PdfToPng(string pdfFilePath, string outputDirPath, CancellationToken cancellationToken);

        /// <summary>
        /// Converts a PDF to a PNG.
        /// </summary>
        /// <param name="input">The PDF byte stream.</param>
        /// <param name="getNewOutput">For each page a new output stream is requested.</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task PdfToPng(Stream input, Func<int, Stream> getNewOutput, CancellationToken cancellationToken);
    }
}