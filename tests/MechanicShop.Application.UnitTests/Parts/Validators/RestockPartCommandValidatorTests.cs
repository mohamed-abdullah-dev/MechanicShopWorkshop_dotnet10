using MechanicShop.Application.Features.Parts.Commands.RestockPart;
using Xunit;

namespace MechanicShop.Application.UnitTests.Parts.Validators;

public class RestockPartCommandValidatorTests
{
    private readonly RestockPartCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        var command = new RestockPartCommand(Guid.NewGuid(), 15);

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
        var command = new RestockPartCommand(Guid.Empty, 15);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RestockPartCommand.PartId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Validate_WithZeroOrNegativeQuantity_ShouldFail(int quantity)
    {
        // Arrange
        var command = new RestockPartCommand(Guid.NewGuid(), quantity);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RestockPartCommand.Quantity));
    }
}
