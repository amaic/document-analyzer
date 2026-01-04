namespace De.Amaic.Shared.Interfaces
{
    public interface IInformationExtractionService
    {
        Task<string> ExtractInformationFromMarkdown(string markdownFilePath, string outputDirPath, CancellationToken cancellationToken);

        Task ExtractInformationFromMarkdown(Stream input, string documentIdentifier, Stream output, CancellationToken cancellationToken);
    }
}