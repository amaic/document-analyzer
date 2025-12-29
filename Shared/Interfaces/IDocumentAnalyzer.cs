namespace De.Amaic.Shared.Interfaces
{
    public interface IDocumentAnalyzer
    {
        Task AnalyzeDocuments(CancellationToken cancellationToken);
    }
}