namespace MechanicShop.Application.Features.Parts.Dtos;

public record PartDto(
    Guid PartId,
    string Name,
    decimal Cost,
    int StockQuantity,
    int ReorderThreshold
);