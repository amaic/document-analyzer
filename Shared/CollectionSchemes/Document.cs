using De.Amaic.Shared.DocumentModels;
using Microsoft.Extensions.VectorData;

namespace De.Amaic.Shared.CollectionSchemes
{
    public static class Document
    {
        public static VectorStoreCollectionDefinition GetDefinition(int dimensions)
        => new()
        {
            Properties =
            [
                new VectorStoreKeyProperty("Id", typeof(Guid)),
                new VectorStoreVectorProperty("Vector", typeof(ReadOnlyMemory<float>), dimensions),

                new VectorStoreDataProperty(nameof(DocumentModelBase.DocumentType), typeof(string)),
                new VectorStoreDataProperty(nameof(DocumentModelBase.DocumentIdentifier), typeof(string)),
            ],
        };
    }
}