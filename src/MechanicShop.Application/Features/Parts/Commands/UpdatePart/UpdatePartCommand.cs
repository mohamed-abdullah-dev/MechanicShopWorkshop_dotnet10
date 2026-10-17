using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Parts.Commands.UpdatePart;

public record UpdatePartCommand(
    Guid PartId,
    string Name,
    decimal Cost,
    int ReorderThreshold
) : IRequest<Result<Updated>>;