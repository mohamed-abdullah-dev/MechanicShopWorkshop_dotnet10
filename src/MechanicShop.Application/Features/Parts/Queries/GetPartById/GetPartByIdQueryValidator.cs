using FluentValidation;

using MechanicShop.Application.Features.Parts.Queries.GetPartsById;

namespace MechanicShop.Application.Features.Parts.Queries.GetPartById;

public class GetPartByIdQueryValidator : AbstractValidator<GetPartByIdQuery>
{
    public GetPartByIdQueryValidator()
    {
        RuleFor(x => x.PartId)
            .NotEmpty().WithMessage("Part ID is required");
    }
}