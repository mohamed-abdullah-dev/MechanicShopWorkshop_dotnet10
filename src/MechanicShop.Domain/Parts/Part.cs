using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts.Events;

namespace MechanicShop.Domain.Parts;

public sealed class Part : AuditableEntity
{
    public const int MaxStockCapacity = 1000;
    public string Name { get; private set; } = null!;
    public decimal Cost { get; private set; }
    public int StockQuantity { get; private set; }
    public int ReorderThreshold { get; private set; }

    private Part()
    { }

    private Part(Guid id, string name, decimal cost, int stockQuantity, int reorderThreshold)
        : base(id)
    {
        Name = name;
        Cost = cost;
        StockQuantity = stockQuantity;
        ReorderThreshold = reorderThreshold;
    }

    public static Result<Part> Create(Guid id, string name, decimal cost, int stockQuantity, int reorderThreshold)
    {
        if (id == Guid.Empty)
        {
            return PartErrors.IdRequired;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return PartErrors.NameRequired;
        }

        if (name.Trim().Length < 2 || name.Trim().Length > 100)
        {
            return PartErrors.NameLengthInvalid;
        }

        if (cost <= 0 || cost > 10000)
        {
            return PartErrors.CostInvalid;
        }

        if (stockQuantity > MaxStockCapacity)
        {
            return PartErrors.MaxStockExceeded;
        }

        if (stockQuantity < 0)
        {
            return PartErrors.StockQuantityInvalid;
        }

        if (reorderThreshold < 0)
        {
            return PartErrors.ReorderThresholdInvalid;
        }

        if (reorderThreshold > MaxStockCapacity)
        {
            return PartErrors.ReorderThresholdExceedsCapacity;
        }

        return new Part(id, name.Trim(), cost, stockQuantity, reorderThreshold);
    }

    public Result<Updated> Update(string name, decimal cost, int reorderThreshold)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return PartErrors.NameRequired;
        }

        if (name.Trim().Length < 2 || name.Trim().Length > 100)
        {
            return PartErrors.NameLengthInvalid;
        }

        if (cost <= 0 || cost > 10000)
        {
            return PartErrors.CostInvalid;
        }

        if (reorderThreshold < 0)
        {
            return PartErrors.ReorderThresholdInvalid;
        }

        if (reorderThreshold > MaxStockCapacity)
        {
            return PartErrors.ReorderThresholdExceedsCapacity;
        }

        Name = name.Trim();
        Cost = cost;
        ReorderThreshold = reorderThreshold;

        return Result.Updated;
    }

    public Result<Updated> DeductStock(int quantity)
    {
        if (quantity <= 0)
        {
            return PartErrors.StockDeductionQuantityInvalid;
        }

        if (quantity > StockQuantity)
        {
            return PartErrors.InsufficientStock;
        }

        var previousStockQuantity = StockQuantity;

        StockQuantity -= quantity;

        if (previousStockQuantity > ReorderThreshold && StockQuantity <= ReorderThreshold)
        {
            AddDomainEvent(new PartLowStockDomainEvent
            {
                PartId = Id,
                PartName = Name,
                CurrentStockQuantity = StockQuantity,
                ReorderThreshold = ReorderThreshold
            });
        }

        return Result.Updated;
    }

    public Result<Updated> Restock(int quantity)
    {
        if (quantity <= 0)
        {
            return PartErrors.RestockQuantityInvalid;
        }

        if (StockQuantity + quantity > MaxStockCapacity)
        {
            return PartErrors.MaxStockExceeded;
        }

        StockQuantity += quantity;

        return Result.Updated;
    }
}
