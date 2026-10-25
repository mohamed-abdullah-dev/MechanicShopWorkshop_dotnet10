using MechanicShop.Application.Features.Parts.Commands.CreatePart;
using MechanicShop.Domain.Parts;
using Xunit;

namespace MechanicShop.Application.UnitTests.Parts.Validators;

public class CreatePartCommandValidatorTests
{
    private readonly CreatePartCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        var command = new CreatePartCommand(
            Name: "Brake Pads",
            Cost: 150m,
            StockQuantity: 20,
            ReorderThreshold: 5);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Validate_WithEmptyOrNullName_ShouldFail(string? name)
    {
        // Arrange
        var command = new CreatePartCommand(
            Name: name!,
            Cost: 150m,
            StockQuantity: 20,
            ReorderThreshold: 5);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePartCommand.Name));
    }

    [Fact]
    public void Validate_WithNameLongerThan100Chars_ShouldFail()
    {
        // Arrange
        var longName = new string('x', 101);
        var command = new CreatePartCommand(
            Name: longName,
            Cost: 150m,
            StockQuantity: 20,
            ReorderThreshold: 5);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePartCommand.Name));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10000)]
    [InlineData(10001)]
    public void Validate_WithCostOutOfExclusiveRange_ShouldFail(decimal cost)
    {
        // Arrange
        var command = new CreatePartCommand(
            Name: "Brake Pads",
            Cost: cost,
            StockQuantity: 20,
            ReorderThreshold: 5);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePartCommand.Cost));
    }

    [Fact]
    public void Validate_WithNegativeStockQuantity_ShouldFail()
    {
        // Arrange
        var command = new CreatePartCommand(
            Name: "Brake Pads",
            Cost: 100m,
            StockQuantity: -1,
            ReorderThreshold: 5);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePartCommand.StockQuantity));
    }

    [Fact]
    public void Validate_WithStockQuantityExceedingMaxCapacity_ShouldFail()
    {
        // Arrange
        var command = new CreatePartCommand(
            Name: "Brake Pads",
            Cost: 100m,
            StockQuantity: Part.MaxStockCapacity + 1,
            ReorderThreshold: 5);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePartCommand.StockQuantity));
    }

    [Fact]
    public void Validate_WithNegativeReorderThreshold_ShouldFail()
    {
        // Arrange
        var command = new CreatePartCommand(
            Name: "Brake Pads",
            Cost: 100m,
            StockQuantity: 10,
            ReorderThreshold: -1);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePartCommand.ReorderThreshold));
    }

    [Fact]
    public void Validate_WithReorderThresholdExceedingMaxCapacity_ShouldFail()
    {
        // Arrange
        var command = new CreatePartCommand(
            Name: "Brake Pads",
            Cost: 100m,
            StockQuantity: 10,
            ReorderThreshold: Part.MaxStockCapacity + 1);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreatePartCommand.ReorderThreshold));
    }
}
