using De.Amaic.Shared.Types;

namespace De.Amaic.Shared.Interfaces
{
    public interface IOpenAIEndpoints
    {
        Task<Model[]?> GetModels(CancellationToken cancellationToken = default);
    }
}