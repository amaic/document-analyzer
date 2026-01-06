using De.Amaic.Shared.DocumentModels;
using Microsoft.Extensions.VectorData;

namespace De.Amaic.Shared.CollectionSchemes
{
    public static class Document
    {
        public static VectorStoreCollectionDefinition GetCollectionDefinition(int dimensions)
        => new()
        {
            Properties =
            [
                new VectorStoreKeyProperty(DocumentPropertyName.Id, typeof(Guid)),
                new VectorStoreVectorProperty(DocumentPropertyName.Vector, typeof(ReadOnlyMemory<float>), dimensions),
                .. DocumentModelBase.GetVectorStoreDataProperties(),
                .. Invoice.GetVectorStoreDataProperties(),
                .. Email.GetVectorStoreDataProperties(),
                .. Miscellaneous.GetVectorStoreDataProperties()
            ],
        };
    }

    public static class DocumentPropertyName
    {
        public const string Id = "id";
        public const string Vector = "vector";        
    }
}