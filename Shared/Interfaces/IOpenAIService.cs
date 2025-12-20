namespace De.Amaic.Shared.Interfaces
{
    public interface IOpenAIService
    {
        Task PngToMarkdown(Stream input, Stream output, CancellationToken cancellationToken);
    }
}