using FluentValidation;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed class CreateRepairTaskPartCommandValidator : AbstractValidator<CreateRepairTaskPartCommand>
{
    public CreateRepairTaskPartCommandValidator()
    {
        // remove cost validation

        RuleFor(x => x.PartId)
            .NotEmpty()
            .WithMessage("Part is required.");

        RuleFor(x => x.QuantityRequired)
            .InclusiveBetween(1, 10)
            .WithMessage("Quantity must be between 1 and 10.");
    }
}