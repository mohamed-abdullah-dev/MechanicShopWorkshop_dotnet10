using MechanicShop.Domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Parts.Commands.RestockPart;

public record RestockPartCommand(Guid PartId, int Quantity)
    : IRequest<Result<Updated>>;
