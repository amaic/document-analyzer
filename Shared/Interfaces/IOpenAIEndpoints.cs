using De.Amaic.Shared.Dtos;

namespace De.Amaic.Shared.Interfaces
{
    public interface IOpenAIEndpoints
    {
        Task<ListDto<ModelDto>?> GetModels(CancellationToken cancellationToken = default);
    }
}