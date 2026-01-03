using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace De.Amaic.Shared.Services
{
    public class EmbeddingGeneratorService(
        ILogger<EmbeddingGeneratorService> logger,
        IOptions<OpenAIOptions> openAIOptions,
        [FromKeyedServices(Globals.EmbeddingGeneratorKey)] IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator
    ) : IEmbeddingGeneratorService
    {
    }
}