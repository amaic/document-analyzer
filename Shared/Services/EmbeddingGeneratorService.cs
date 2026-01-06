using System.Text.Json;
using De.Amaic.Shared.CollectionSchemes;
using De.Amaic.Shared.DocumentModels;
using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.VectorData;

namespace De.Amaic.Shared.Services
{
    public class EmbeddingGeneratorService : IEmbeddingGeneratorService
    {
        public EmbeddingGeneratorService(
            ILogger<EmbeddingGeneratorService> logger,
            IOptions<OpenAIOptions> openAIOptionsWrapper,
            IGuidProvider guidProvider,
            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
            VectorStoreCollection<object, Dictionary<string, object>> documentCollection
            )
        {
            _logger = logger;
            _embeddingOptions = openAIOptionsWrapper.Value.Embedding;
            _guidProvider = guidProvider;
            _embeddingGenerator = embeddingGenerator;
            _documentCollection = documentCollection;

            _documentCollection.EnsureCollectionExistsAsync();
        }

        private readonly ILogger<EmbeddingGeneratorService> _logger;
        private readonly EmbeddingOptions _embeddingOptions;
        private readonly IGuidProvider _guidProvider;
        private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
        private readonly VectorStoreCollection<object, Dictionary<string, object>> _documentCollection;

        public async Task GenerateEmbedding(string jsonFilePath, CancellationToken cancellationToken)
        {
            _logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(GenerateEmbedding));

            if (File.Exists(jsonFilePath) == false) throw new FileNotFoundException(jsonFilePath);

            var jsonFile = File.OpenRead(jsonFilePath);

            var document = await JsonSerializer.DeserializeAsync<DocumentModelBase>(jsonFile, cancellationToken: cancellationToken)
                           ?? throw new InvalidOperationException($"Failed to deserialize document model from file {jsonFilePath}.");

            var content = document.GetContent();

            var embedding = await _embeddingGenerator.GenerateAsync(content, cancellationToken: cancellationToken);
            if (embedding.Dimensions != _embeddingOptions.Dimensions)
                throw new InvalidOperationException($"Generated embedding dimension {embedding.Dimensions} does not match expected dimension {_embeddingOptions.Dimensions}.");

            var propertyValues = document.GetPropertyValues().Concat(new Dictionary<string, object>
            {
                { DocumentPropertyName.Id, _guidProvider.NewGuid() },
                { DocumentPropertyName.Vector, embedding.Vector }
            })
            .ToDictionary(x => x.Key, x => x.Value);

            await _documentCollection.UpsertAsync(propertyValues, cancellationToken);
        }

    }
}