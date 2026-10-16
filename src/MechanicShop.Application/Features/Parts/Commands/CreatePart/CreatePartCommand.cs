using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Parts.Commands.CreatePart;

public record CreatePartCommand(
    string Name,
    decimal Cost,
    int StockQuantity,
    int ReorderThreshold
) : IRequest<Result<PartDto>>;