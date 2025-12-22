namespace De.Amaic.Shared.Interfaces
{
    public interface IDocumentAnalyzer
    {
        Task AnalyseDocument(CancellationToken cancellationToken);
    }
}