using FluentValidation;

using MechanicShop.Domain.Parts;

namespace MechanicShop.Application.Features.Parts.Commands.UpdatePart;

public class UpdatePartCommandValidator : AbstractValidator<UpdatePartCommand>
{
    public UpdatePartCommandValidator()
    {
        RuleFor(x => x.PartId)
            .NotEmpty().WithMessage("Part ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Part Name is required")
            .MaximumLength(100);

        RuleFor(x => x.Cost)
            .NotEmpty().WithMessage("Part cost is required")
            .ExclusiveBetween(0, 10000).WithMessage("The Part cost must be greater than 0 and less than 10000");

        RuleFor(x => x.ReorderThreshold)
            .NotEmpty().WithMessage("Reorder threshold is required")
            .GreaterThanOrEqualTo(0).WithMessage("Reorder threshold must be greater than or equal to 0")
            .LessThanOrEqualTo(Part.MaxStockCapacity)
            .WithMessage($"Reorder threshold cannot exceed {Part.MaxStockCapacity}.");
    }
}