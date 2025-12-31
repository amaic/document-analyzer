namespace De.Amaic.Shared.Interfaces
{
    public interface IDocumentAnalyzer
    {
        Task AnalyzeDocuments(CancellationToken cancellationToken);

        Task AnalyzeDocuments_V2(CancellationToken cancellationToken);
    }
}