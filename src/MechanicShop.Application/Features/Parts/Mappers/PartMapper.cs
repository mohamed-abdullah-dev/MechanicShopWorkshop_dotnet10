using System.Linq.Expressions;

using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Domain.Parts;

namespace MechanicShop.Application.Features.Parts.Mappers;

public static class PartMapper
{
    public static Expression<Func<Part, PartDto>> ToDto => part => new PartDto(
        part.Id,
        part.Name,
        part.Cost,
        part.StockQuantity,
        part.ReorderThreshold);

    public static PartDto MapToDto(this Part part)
    {
        return new PartDto(part.Id, part.Name, part.Cost, part.StockQuantity, part.ReorderThreshold);
    }
}