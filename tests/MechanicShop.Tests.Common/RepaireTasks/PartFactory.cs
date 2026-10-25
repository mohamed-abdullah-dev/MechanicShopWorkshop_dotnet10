using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts;

namespace MechanicShop.Tests.Common.RepaireTasks;

public static class PartFactory
{
    public static Result<Part> CreatePart(
        Guid? id = null,
        string? name = null,
        decimal? cost = null,
        int? stockQuantity = null,
        int? reorderThreshold = null,
        int? quantity = null)
    {
        return Part.Create(
            id ?? Guid.NewGuid(),
            name ?? "Brake Pad",
            cost ?? 100,
            stockQuantity ?? quantity ?? 2,
            reorderThreshold ?? 10);
    }
}
