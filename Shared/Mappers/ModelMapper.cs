using De.Amaic.Shared.Dtos;
using De.Amaic.Shared.Types;
using Riok.Mapperly.Abstractions;

namespace De.Amaic.Shared.Mappers
{
    [Mapper]
    public partial class ModelMapper
    {
        [MapProperty(source: nameof(ModelDto.Created), target: nameof(Model.Created), Use = nameof(MapCreated))]
        public partial Model MapModelDtoToModel(ModelDto dto);

        private static DateTimeOffset MapCreated(int created)
        => DateTimeOffset.FromUnixTimeSeconds(created);

    }
}