namespace MechanicShop.Contracts.Requests.Parts;

public record UpdatePartRequest(
    string Name,
    decimal Cost,
    int ReorderThreshold
);