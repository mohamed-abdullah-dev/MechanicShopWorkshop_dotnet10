// what is the Navigation property? :https://chatgpt.com/s/t_6ab70ae6df208191bf3923858fde5131

using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts.Events;

namespace MechanicShop.Domain.Parts;

public sealed class Part : AuditableEntity
{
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

        if(string.IsNullOrWhiteSpace(name))
        {
            return PartErrors.NameRequired;
        }

        if (cost <= 0 || cost > 10000)
        {
            return PartErrors.CostInvalid;
        }

        if (stockQuantity < 0 ) // final decision: قطعة جديدة في الكتالوج لسه ماوصلتش الشحنة بتاعتها؟ يعني StockQuantity = 0 وقت الإنشاء. بالشرط الحالي، مش هتقدر تسجّلها في الكتالوج أصلًا إلا لما توصل أول شحنة — رغم إن "0 في المخزن دلوقتي" حالة طبيعية جدًا.
        {
            return PartErrors.StockQuantityInvalid;
        }

        if (reorderThreshold < 0) // final decision: معناها "نبهني بس لما تخلص خالص". ده اختيار منطقي لقطعة مش بتتطلب كتير
        {
            return PartErrors.ReorderThresholdInvalid;
        }

        return new Part(id, name.Trim(), cost, stockQuantity, reorderThreshold);
    }

    public Result<Updated> Update(string name, decimal cost, int reorderThreshold)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return PartErrors.NameRequired;
        }

        if (cost <= 0 || cost > 10000)
        {
            return PartErrors.CostInvalid;
        }

        if (reorderThreshold < 0) // final decision: معناها "نبهني بس لما تخلص خالص". ده اختيار منطقي لقطعة مش بتتطلب كتير
        {
            return PartErrors.ReorderThresholdInvalid;
        }

        Name = name.Trim();
        Cost = cost;
        ReorderThreshold = reorderThreshold;

        return Result.Updated;
    }

    public Result<Updated> DeductStock(int quantity) // خصم من المخزون
    {
        if (quantity <= 0)
        {
            return PartErrors.StockDeductionQuantityInvalid;
        }

        if (quantity > StockQuantity)
        {
            return PartErrors.InsufficientStock; // Q: ليه لم نستخدم QuantityInvalid error    // answer: https://chatgpt.com/s/t_6aad54419d30819197fb6573916ccefd
        }

        var previousStockQuantity = StockQuantity;

        StockQuantity -= quantity;

        if ( previousStockQuantity > ReorderThreshold && StockQuantity <= ReorderThreshold)
        {
            // واقفين عند السطر ده وعايزن نسئل ليه كلود اختار اني يعمل adddomainEvent هنا بينما البشمهدس بيعمل addDomainEvent في ال handler in app layer ؟؟؟؟؟؟؟؟؟؟؟
            // answer: https://chatgpt.com/s/t_6aac8f1986848191a47d6465807b7e20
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
        if( quantity <= 0)
        {
            return PartErrors.RestockQuantityInvalid;
        }

        StockQuantity += quantity;

        return Result.Updated;
    }

}
