using De.Amaic.Shared.Dtos;
using De.Amaic.Shared.Mappers;
using De.Amaic.Shared.Types;

namespace De.Amaic.Shared.Extensions
{
    public static class ListMapperExtensions
    {
        public static Model[]? ToModelArray(this ListDto<ModelDto>? dto)
        => dto == null ? null : ListMapper.Map(dto);
    }
}