using MechanicShop.Application.Features.Parts.Commands.UpdatePart;
using MechanicShop.Domain.Parts;
using Xunit;

namespace MechanicShop.Application.UnitTests.Parts.Validators;

public class UpdatePartCommandValidatorTests
{
    private readonly UpdatePartCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        var command = new UpdatePartCommand(
            PartId: Guid.NewGuid(),
            Name: "Updated Spark Plug",
            Cost: 200m,
            ReorderThreshold: 10);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyPartId_ShouldFail()
    {
        // Arrange
        var command = new UpdatePartCommand(
            PartId: Guid.Empty,
            Name: "Updated Spark Plug",
            Cost: 200m,
            ReorderThreshold: 10);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdatePartCommand.PartId));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Validate_WithEmptyOrNullName_ShouldFail(string? name)
    {
        // Arrange
        var command = new UpdatePartCommand(
            PartId: Guid.NewGuid(),
            Name: name!,
            Cost: 200m,
            ReorderThreshold: 10);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdatePartCommand.Name));
    }

    [Fact]
    public void Validate_WithNameLongerThan100Chars_ShouldFail()
    {
        // Arrange
        var longName = new string('x', 101);
        var command = new UpdatePartCommand(
            PartId: Guid.NewGuid(),
            Name: longName,
            Cost: 200m,
            ReorderThreshold: 10);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdatePartCommand.Name));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10000)]
    [InlineData(10001)]
    public void Validate_WithCostOutOfExclusiveRange_ShouldFail(decimal cost)
    {
        // Arrange
        var command = new UpdatePartCommand(
            PartId: Guid.NewGuid(),
            Name: "Valid Name",
            Cost: cost,
            ReorderThreshold: 10);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdatePartCommand.Cost));
    }

    [Fact]
    public void Validate_WithNegativeReorderThreshold_ShouldFail()
    {
        // Arrange
        var command = new UpdatePartCommand(
            PartId: Guid.NewGuid(),
            Name: "Valid Name",
            Cost: 100m,
            ReorderThreshold: -1);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdatePartCommand.ReorderThreshold));
    }

    [Fact]
    public void Validate_WithReorderThresholdExceedingMaxCapacity_ShouldFail()
    {
        // Arrange
        var command = new UpdatePartCommand(
            PartId: Guid.NewGuid(),
            Name: "Valid Name",
            Cost: 100m,
            ReorderThreshold: Part.MaxStockCapacity + 1);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdatePartCommand.ReorderThreshold));
    }
}
