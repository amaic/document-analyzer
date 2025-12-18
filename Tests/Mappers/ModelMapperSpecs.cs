using De.Amaic.Shared.Dtos;
using De.Amaic.Shared.Mappers;
using De.Amaic.Shared.Types;
using FluentAssertions;

namespace Tests.Mappers
{
    public class ModelMapperSpecs
    {
        [Fact]
        public void MapFromModelDto_ShouldMap_Correctly()
        {
            // Arrange
            var dto = new ModelDto
            {
                Id = "model-id-1",
                Object = "model",
                Created = 1686935002,
                OwnedBy = "organization-owner"
            };

            var expected = new Model(
                Id: "model-id-1",
                Object: "model",
                Created: DateTimeOffset.FromUnixTimeSeconds(1686935002),
                OwnedBy: "organization-owner"
            );

            var mapper = new ModelMapper();

            // Act
            var result = mapper.MapModelDtoToModel(dto);

            // Assert
            result.Should().BeEquivalentTo(expected);
        }
    }
}