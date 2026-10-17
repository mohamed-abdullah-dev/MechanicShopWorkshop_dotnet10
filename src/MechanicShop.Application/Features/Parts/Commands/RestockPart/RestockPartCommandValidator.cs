using FluentValidation;
namespace MechanicShop.Application.Features.Parts.Commands.RestockPart;

public class RestockPartCommandValidator : AbstractValidator<RestockPartCommand>
{
    public RestockPartCommandValidator()
    {
        RuleFor(x => x.PartId)
            .NotEmpty();
        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("You must restock at least 1 item.");
    }
}
