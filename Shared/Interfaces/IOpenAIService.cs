namespace De.Amaic.Shared.Interfaces
{
    public interface IOpenAIService
    {
        Task<string> PngToMarkdown(string pngFilePath, string outputDirPath, CancellationToken cancellationToken);

        Task PngToMarkdown(Stream input, Stream output, CancellationToken cancellationToken);
    }
}