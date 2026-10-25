using MechanicShop.Application.Features.Parts.Mappers;
using MechanicShop.Domain.Parts;
using Xunit;

namespace MechanicShop.Application.UnitTests.Parts.Mappers;

public class PartMapperTests
{
    [Fact]
    public void MapToDto_ShouldMapAllPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var part = Part.Create(
            id: id,
            name: "Oil Filter",
            cost: 45m,
            stockQuantity: 15,
            reorderThreshold: 4).Value;

        // Act
        var dto = part.MapToDto();

        // Assert
        Assert.NotNull(dto);
        Assert.Equal(id, dto.PartId);
        Assert.Equal("Oil Filter", dto.Name);
        Assert.Equal(45m, dto.Cost);
        Assert.Equal(15, dto.StockQuantity);
        Assert.Equal(4, dto.ReorderThreshold);
    }

    [Fact]
    public void ToDto_Expression_ShouldProjectCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var part = Part.Create(
            id: id,
            name: "Brake Fluid",
            cost: 25m,
            stockQuantity: 30,
            reorderThreshold: 10).Value;

        var list = new List<Part> { part };

        // Act
        var dtos = list.AsQueryable().Select(PartMapper.ToDto).ToList();

        // Assert
        Assert.Single(dtos);
        var dto = dtos[0];
        Assert.Equal(id, dto.PartId);
        Assert.Equal("Brake Fluid", dto.Name);
        Assert.Equal(25m, dto.Cost);
        Assert.Equal(30, dto.StockQuantity);
        Assert.Equal(10, dto.ReorderThreshold);
    }
}
