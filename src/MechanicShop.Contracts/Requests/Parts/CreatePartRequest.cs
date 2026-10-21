namespace MechanicShop.Contracts.Requests.Parts;

public record CreatePartRequest(
    string Name,
    decimal Cost,
    int StockQuantity,
    int ReorderThreshold
);
