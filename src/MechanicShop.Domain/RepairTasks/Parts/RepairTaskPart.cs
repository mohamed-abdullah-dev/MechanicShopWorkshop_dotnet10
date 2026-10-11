using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts;

namespace MechanicShop.Domain.RepairTasks.Parts;

public sealed class RepairTaskPart // NOTE: we don't use :AuditableEntity Copilot Answer: because we  don't need to track the creation and modification of this entity, we just need to track the creation and modification of the RepairTask entity that owns it
                                   // https://chatgpt.com/s/t_6ab6967b95908191ba03fdb22a980e22
{
    public Guid RepairTaskId { get; private set; }
    public Guid PartId { get; private set; }
    public int QuantityRequired { get; private set; }
    public decimal UnitCostSnapshot { get; private set; }

    public Part Part { get; private set; } = null!;

    private RepairTaskPart()
    { }

    // private RepairTaskPart(Guid partId, int quantityRequired , Guid repairTaskId, decimal unitCostSnapshot)
    // {
    //     RepairTaskId = repairTaskId;
    //     PartId = partId;
    //     QuantityRequired = quantityRequired;
    //     UnitCostSnapshot = unitCostSnapshot;
    // }

    // Note: chat gpt suggested to change the constructor to accept a Part object instead of partId and unitCostSnapshot separately,
    //        and we use part object to get the partId and unitCostSnapshot  https://chatgpt.com/s/t_6ab694e06bfc8191a1cf40282f42a772

    private RepairTaskPart(Guid repairTaskId,Part part,int quantityRequired)
    {
        RepairTaskId = repairTaskId;
        PartId = part.Id;
        QuantityRequired = quantityRequired;
        UnitCostSnapshot = part.Cost;
        Part = part;
    }

    public static Result<RepairTaskPart> Create(Guid repairTaskId, Part part, int quantityRequired)
    {
        if (part is null)
        {
            return RepairTaskPartErrors.PartRequired;
        }

        if (quantityRequired <= 0 || quantityRequired > 100)
        {
            return RepairTaskPartErrors.QuantityInvalid;
        }

        if (repairTaskId == Guid.Empty) // Q: what about the null case? answer: Guid is a value type, so it can't be null. The default value for a Guid is Guid.Empty, which is why we check for that instead of null.
        {
            return RepairTaskPartErrors.RepairTaskIdRequired;
        }

        // Q: where is UnitCostSnapshot validation?
        // answer:
        //          1- Part.cost is not a input
        //          2- Part.cost معمول ليها validation in Part.Create method

        // return new RepairTaskPart(repairTaskId, part.Id, quantityRequired, part.Cost)
        // {
        //     Part = part, // Q: ليه عملنا ده هنا وليس في الكونستركتور؟ زي اخواته ؟   // answer: https://chatgpt.com/s/t_6ab68a7fb3d88191b49092ca6185eb3d
        // };

        return new RepairTaskPart(repairTaskId, part, quantityRequired); // after implement chat GPT suggestion
    }

    public Result<Updated> UpdateQuantity(int quantityRequired)
    {
        if (quantityRequired <= 0 || quantityRequired > 100)
        {
            return RepairTaskPartErrors.QuantityInvalid;
        }

        QuantityRequired = quantityRequired;

        return Result.Updated;
    }

}