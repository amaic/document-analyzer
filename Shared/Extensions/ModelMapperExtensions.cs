using De.Amaic.Shared.Dtos;
using De.Amaic.Shared.Mappers;
using De.Amaic.Shared.Types;

namespace De.Amaic.Shared.Extensions
{
    public static class ModelMapperExtensions
    {
        public static Model ToModel(this ModelDto dto)
        => ModelMapper.Instance.Map(dto);
    }
}