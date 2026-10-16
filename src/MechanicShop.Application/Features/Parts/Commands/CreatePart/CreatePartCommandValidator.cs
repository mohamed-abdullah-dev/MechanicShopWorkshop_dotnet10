using FluentValidation;

using MechanicShop.Domain.Parts;

namespace MechanicShop.Application.Features.Parts.Commands.CreatePart;

public class CreatePartCommandValidator : AbstractValidator<CreatePartCommand>
{
    public CreatePartCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Part Name is required")
            .MaximumLength(100);

        RuleFor(x => x.Cost)
            .NotEmpty().WithMessage("Part cost is required")
            .ExclusiveBetween(0, 10000).WithMessage("The Part cost must be greater than 0 and less than 10000");

        RuleFor(x => x.StockQuantity)
            .NotEmpty().WithMessage("Stock quantity is required")
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity must be greater than or equal to 0")
            .LessThanOrEqualTo(Part.MaxStockCapacity)
            .WithMessage($"Stock cannot exceed {Part.MaxStockCapacity}.");

        RuleFor(x => x.ReorderThreshold)
            .NotEmpty().WithMessage("Reorder threshold is required")
            .GreaterThanOrEqualTo(0).WithMessage("Reorder threshold must be greater than or equal to 0")
            .LessThanOrEqualTo(Part.MaxStockCapacity)
            .WithMessage($"Reorder threshold cannot exceed {Part.MaxStockCapacity}.");

    }
}