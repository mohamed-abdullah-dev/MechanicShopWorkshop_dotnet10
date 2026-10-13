using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts;

namespace MechanicShop.Domain.RepairTasks.Parts;

public sealed class RepairTaskPart
{
    public Guid RepairTaskId { get; private set; }
    public Guid PartId { get; private set; }
    public int QuantityRequired { get; private set; }
    public decimal UnitCostSnapshot { get; private set; }

    public Part Part { get; private set; } = null!;

    private RepairTaskPart()
    { }

    private RepairTaskPart(Guid repairTaskId, Part part, int quantityRequired)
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

        if (repairTaskId == Guid.Empty)
        {
            return RepairTaskPartErrors.RepairTaskIdRequired;
        }

        return new RepairTaskPart(repairTaskId, part, quantityRequired);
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