using MechanicShop.Domain.RepairTasks.Parts;
using MechanicShop.Tests.Common.RepaireTasks;
using Xunit;

namespace MechanicShop.Domain.UnitTests.Parts;

public class RepairTaskPartTests
{
    // ==========================================
    // 1. Create Method Tests
    // ==========================================

    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        // Arrange
        var repairTaskId = Guid.NewGuid();
        var part = PartFactory.CreatePart(cost: 120m).Value;
        var quantity = 4;

        // Act
        var result = RepairTaskPart.Create(repairTaskId, part, quantity);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(repairTaskId, result.Value.RepairTaskId);
        Assert.Equal(part.Id, result.Value.PartId);
        Assert.Equal(quantity, result.Value.QuantityRequired);
        Assert.Equal(part.Cost, result.Value.UnitCostSnapshot);
        Assert.Equal(part, result.Value.Part);
    }

    [Fact]
    public void Create_WithNullPart_ShouldFail()
    {
        // Arrange
        var repairTaskId = Guid.NewGuid();

        // Act
        var result = RepairTaskPart.Create(repairTaskId, null!, 2);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(RepairTaskPartErrors.PartRequired, result.TopError);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Create_WithZeroOrNegativeQuantity_ShouldFail(int quantity)
    {
        // Arrange
        var repairTaskId = Guid.NewGuid();
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = RepairTaskPart.Create(repairTaskId, part, quantity);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(RepairTaskPartErrors.QuantityInvalid, result.TopError);
    }

    [Fact]
    public void Create_WithQuantityGreaterThan100_ShouldFail()
    {
        // Arrange
        var repairTaskId = Guid.NewGuid();
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = RepairTaskPart.Create(repairTaskId, part, 101);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(RepairTaskPartErrors.QuantityInvalid, result.TopError);
    }

    [Fact]
    public void Create_WithEmptyRepairTaskId_ShouldFail()
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = RepairTaskPart.Create(Guid.Empty, part, 1);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(RepairTaskPartErrors.RepairTaskIdRequired, result.TopError);
    }

    [Fact]
    public void Create_ShouldSnapshotUnitCostFromPart()
    {
        // Arrange: Part has cost 250m
        var repairTaskId = Guid.NewGuid();
        var part = PartFactory.CreatePart(cost: 250m).Value;

        // Act
        var result = RepairTaskPart.Create(repairTaskId, part, 2);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(250m, result.Value.UnitCostSnapshot);
    }

    // ==========================================
    // 2. UpdateQuantity Method Tests
    // ==========================================

    [Fact]
    public void UpdateQuantity_WithValidQuantity_ShouldSucceed()
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;
        var item = RepairTaskPart.Create(Guid.NewGuid(), part, 2).Value;

        // Act
        var result = item.UpdateQuantity(5);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(5, item.QuantityRequired);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void UpdateQuantity_WithZeroOrNegativeQuantity_ShouldFail(int quantity)
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;
        var item = RepairTaskPart.Create(Guid.NewGuid(), part, 2).Value;

        // Act
        var result = item.UpdateQuantity(quantity);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(RepairTaskPartErrors.QuantityInvalid, result.TopError);
        Assert.Equal(2, item.QuantityRequired); // Unchanged
    }

    [Fact]
    public void UpdateQuantity_WithQuantityGreaterThan100_ShouldFail()
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;
        var item = RepairTaskPart.Create(Guid.NewGuid(), part, 2).Value;

        // Act
        var result = item.UpdateQuantity(101);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(RepairTaskPartErrors.QuantityInvalid, result.TopError);
        Assert.Equal(2, item.QuantityRequired); // Unchanged
    }
}
