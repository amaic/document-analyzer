namespace De.Amaic.Shared.Interfaces
{
    public interface IDocumentAnalyzer
    {
        Task AnalyseDocuments(CancellationToken cancellationToken);
    }
}