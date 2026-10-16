namespace MechanicShop.Application.Features.Parts.Commands.RemovePart;

using FluentValidation;
public class DeletePartCommandValidator : AbstractValidator<DeletePartCommand>
{
    public DeletePartCommandValidator()
    {
        RuleFor(x => x.PartId).NotEmpty().WithMessage("Part ID is required.");
    }
}