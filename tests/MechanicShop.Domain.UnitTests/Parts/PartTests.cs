using MechanicShop.Domain.Parts;
using MechanicShop.Domain.Parts.Events;
using MechanicShop.Tests.Common.RepaireTasks;
using Xunit;

namespace MechanicShop.Domain.UnitTests.Parts;

public class PartTests
{
    // ==========================================
    // 1. Create Method Tests
    // ==========================================

    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Brake Pads";
        var cost = 150m;
        var stockQuantity = 20;
        var reorderThreshold = 5;

        // Act
        var result = Part.Create(id, name, cost, stockQuantity, reorderThreshold);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(id, result.Value.Id);
        Assert.Equal(name, result.Value.Name);
        Assert.Equal(cost, result.Value.Cost);
        Assert.Equal(stockQuantity, result.Value.StockQuantity);
        Assert.Equal(reorderThreshold, result.Value.ReorderThreshold);
        Assert.Empty(result.Value.DomainEvents);
    }

    [Fact]
    public void Create_WithEmptyId_ShouldFail()
    {
        // Act
        var result = PartFactory.CreatePart(id: Guid.Empty);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.IdRequired, result.TopError);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithEmptyOrWhitespaceName_ShouldFail(string? name)
    {
        // Act
        var result = Part.Create(Guid.NewGuid(), name!, 100m, 10, 5);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.NameRequired, result.TopError);
    }

    [Fact]
    public void Create_WithNameShorterThan2Chars_ShouldFail()
    {
        // Act
        var result = PartFactory.CreatePart(name: "A");

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.NameLengthInvalid, result.TopError);
    }

    [Fact]
    public void Create_WithNameLongerThan100Chars_ShouldFail()
    {
        // Arrange
        var longName = new string('x', 101);

        // Act
        var result = PartFactory.CreatePart(name: longName);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.NameLengthInvalid, result.TopError);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Create_WithZeroOrNegativeCost_ShouldFail(decimal cost)
    {
        // Act
        var result = PartFactory.CreatePart(cost: cost);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.CostInvalid, result.TopError);
    }

    [Fact]
    public void Create_WithCostGreaterThan10000_ShouldFail()
    {
        // Act
        var result = PartFactory.CreatePart(cost: 10001m);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.CostInvalid, result.TopError);
    }

    [Fact]
    public void Create_WithNegativeStockQuantity_ShouldFail()
    {
        // Act
        var result = PartFactory.CreatePart(stockQuantity: -1);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.StockQuantityInvalid, result.TopError);
    }

    [Fact]
    public void Create_WithStockQuantityExceedingMaxCapacity_ShouldFail()
    {
        // Act
        var result = PartFactory.CreatePart(stockQuantity: Part.MaxStockCapacity + 1);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.MaxStockExceeded, result.TopError);
    }

    [Fact]
    public void Create_WithNegativeReorderThreshold_ShouldFail()
    {
        // Act
        var result = PartFactory.CreatePart(reorderThreshold: -1);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.ReorderThresholdInvalid, result.TopError);
    }

    [Fact]
    public void Create_WithReorderThresholdExceedingMaxCapacity_ShouldFail()
    {
        // Act
        var result = PartFactory.CreatePart(reorderThreshold: Part.MaxStockCapacity + 1);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.ReorderThresholdExceedsCapacity, result.TopError);
    }

    // ==========================================
    // 2. Update Method Tests
    // ==========================================

    [Fact]
    public void Update_WithValidData_ShouldSucceed()
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;
        var newName = "Updated Spark Plug";
        var newCost = 250m;
        var newThreshold = 8;

        // Act
        var result = part.Update(newName, newCost, newThreshold);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(newName, part.Name);
        Assert.Equal(newCost, part.Cost);
        Assert.Equal(newThreshold, part.ReorderThreshold);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Update_WithEmptyOrWhitespaceName_ShouldFail(string? name)
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = part.Update(name!, 100m, 5);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.NameRequired, result.TopError);
    }

    [Theory]
    [InlineData("X")] // Less than 2 chars
    public void Update_WithNameTooShort_ShouldFail(string name)
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = part.Update(name, 100m, 5);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.NameLengthInvalid, result.TopError);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(10001)]
    public void Update_WithInvalidCost_ShouldFail(decimal cost)
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = part.Update("Valid Name", cost, 5);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.CostInvalid, result.TopError);
    }

    [Fact]
    public void Update_WithNegativeReorderThreshold_ShouldFail()
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = part.Update("Valid Name", 100m, -1);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.ReorderThresholdInvalid, result.TopError);
    }

    [Fact]
    public void Update_WithReorderThresholdExceedingMaxCapacity_ShouldFail()
    {
        // Arrange
        var part = PartFactory.CreatePart().Value;

        // Act
        var result = part.Update("Valid Name", 100m, Part.MaxStockCapacity + 1);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.ReorderThresholdExceedsCapacity, result.TopError);
    }

    // ==========================================
    // 3. DeductStock Method Tests
    // ==========================================

    [Fact]
    public void DeductStock_WithValidQuantity_ShouldDecreaseStock()
    {
        // Arrange
        var part = PartFactory.CreatePart(stockQuantity: 20, reorderThreshold: 5).Value;

        // Act
        var result = part.DeductStock(5);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(15, part.StockQuantity);
        Assert.Empty(part.DomainEvents);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void DeductStock_WithZeroOrNegativeQuantity_ShouldFail(int quantity)
    {
        // Arrange
        var part = PartFactory.CreatePart(stockQuantity: 10).Value;

        // Act
        var result = part.DeductStock(quantity);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.StockDeductionQuantityInvalid, result.TopError);
    }

    [Fact]
    public void DeductStock_WithQuantityGreaterThanStock_ShouldFail()
    {
        // Arrange
        var part = PartFactory.CreatePart(stockQuantity: 5).Value;

        // Act
        var result = part.DeductStock(6);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.InsufficientStock, result.TopError);
        Assert.Equal(5, part.StockQuantity);
    }

    [Fact]
    public void DeductStock_WhenStockDropsToOrBelowThreshold_ShouldRaiseDomainEvent()
    {
        // Arrange: previous stock is 10, threshold is 5. Deduct 6 -> stock becomes 4 (<= 5)
        var part = PartFactory.CreatePart(stockQuantity: 10, reorderThreshold: 5).Value;

        // Act
        var result = part.DeductStock(6);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(4, part.StockQuantity);
        Assert.Single(part.DomainEvents);

        var domainEvent = Assert.IsType<PartLowStockDomainEvent>(part.DomainEvents.First());
        Assert.Equal(part.Id, domainEvent.PartId);
        Assert.Equal(part.Name, domainEvent.PartName);
        Assert.Equal(4, domainEvent.CurrentStockQuantity);
        Assert.Equal(5, domainEvent.ReorderThreshold);
    }

    [Fact]
    public void DeductStock_WhenStockAlreadyBelowThreshold_ShouldNotRaiseDuplicateDomainEvent()
    {
        // Arrange: previous stock is already at threshold (5), threshold is 5.
        // Rule: previousStockQuantity > ReorderThreshold && StockQuantity <= ReorderThreshold
        var part = PartFactory.CreatePart(stockQuantity: 5, reorderThreshold: 5).Value;

        // Act
        var result = part.DeductStock(1);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(4, part.StockQuantity);
        Assert.Empty(part.DomainEvents);
    }

    // ==========================================
    // 4. Restock Method Tests
    // ==========================================

    [Fact]
    public void Restock_WithValidQuantity_ShouldIncreaseStock()
    {
        // Arrange
        var part = PartFactory.CreatePart(stockQuantity: 10).Value;

        // Act
        var result = part.Restock(15);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(25, part.StockQuantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Restock_WithZeroOrNegativeQuantity_ShouldFail(int quantity)
    {
        // Arrange
        var part = PartFactory.CreatePart(stockQuantity: 10).Value;

        // Act
        var result = part.Restock(quantity);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.RestockQuantityInvalid, result.TopError);
    }

    [Fact]
    public void Restock_WhenResultExceedsMaxCapacity_ShouldFail()
    {
        // Arrange: stock is 990, try to restock 20 -> 1010 > 1000
        var part = PartFactory.CreatePart(stockQuantity: 990).Value;

        // Act
        var result = part.Restock(20);

        // Assert
        Assert.True(result.IsError);
        Assert.Equal(PartErrors.MaxStockExceeded, result.TopError);
        Assert.Equal(990, part.StockQuantity);
    }
}
