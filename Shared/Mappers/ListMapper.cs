using De.Amaic.Shared.Dtos;
using De.Amaic.Shared.Extensions;
using De.Amaic.Shared.Types;
using Riok.Mapperly.Abstractions;

namespace De.Amaic.Shared.Mappers
{
    [Mapper]
    public partial class ListMapper
    {
        public static readonly ListMapper Instance = new();

        public static Model[] Map(ListDto<ModelDto> dto)
        => dto.Data.Select(x => x.ToModel()).ToArray();
    }
}