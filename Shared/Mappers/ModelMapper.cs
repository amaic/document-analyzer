using De.Amaic.Shared.Dtos;
using De.Amaic.Shared.Types;
using Riok.Mapperly.Abstractions;

namespace De.Amaic.Shared.Mappers
{
    [Mapper]
    public partial class ModelMapper
    {
        public static readonly ModelMapper Instance = new();

        [MapProperty(source: nameof(ModelDto.Created), target: nameof(Model.Created), Use = nameof(MapCreated))]
        public partial Model Map(ModelDto dto);

        private static DateTimeOffset MapCreated(int created)
        => DateTimeOffset.FromUnixTimeSeconds(created);

    }
}