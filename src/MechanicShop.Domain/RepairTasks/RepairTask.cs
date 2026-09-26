using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;

namespace MechanicShop.Domain.RepairTasks;

public sealed class RepairTask : AuditableEntity
{
    public string Name { get; private set; }
    public decimal LaborCost { get; private set; }
    public RepairDurationInMinutes EstimatedDurationInMins { get; private set; }
    private readonly List<RepairTaskPart> _repairTaskParts = [];
    public IEnumerable<RepairTaskPart> RepairTaskParts => _repairTaskParts.AsReadOnly();
    public decimal TotalCost => LaborCost + RepairTaskParts.Sum(p => p.UnitCostSnapshot * p.QuantityRequired);

#pragma warning disable CS8618

    private RepairTask()
    { }

#pragma warning restore CS8618

    private RepairTask(
        Guid id,
        string name,
        decimal laborCost,
        RepairDurationInMinutes estimatedDurationInMins,
        List<RepairTaskPart> repairTaskParts)
        : base(id)
    {
        Name = name;
        LaborCost = laborCost;
        EstimatedDurationInMins = estimatedDurationInMins;
        // NOTE: _repairTaskParts = repairTaskParts;
        // here _repairTaskParts and repairTaskParts are now pointing to the same list in memory, so any changes made in the external list(repairTaskParts) will also affect the internal
        // so you should do this ↓
        _repairTaskParts = [.. repairTaskParts]; // شرح الفكره : https://chatgpt.com/s/t_6ab6c4eba85081918170a1e7bb1888ca  // ال syntax: https://chatgpt.com/s/t_6ab6c543316c81918e6f08dd3bf159d6
        // next 2 lines are alternative ways to copy the list
        // _repairTaskParts = new List<RepairTaskPart>(repairTaskParts);
        // _repairTaskParts = repairTaskParts.ToList();
    }

    public static Result<RepairTask> Create(
        Guid id,
        string name,
        decimal laborCost,
        RepairDurationInMinutes estimatedDurationInMins,
        List<RepairTaskPart> repairTaskParts)
    {
        // new validation was not exist in eng code
        if (repairTaskParts is null || repairTaskParts.Count == 0)
        {
            return RepairTaskErrors.PartsRequired; // at least one part is required
        }

        // new validation was not exist in eng code
        if (HasDuplicateParts(repairTaskParts))
        {
            return RepairTaskErrors.DuplicatePart;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return RepairTaskErrors.NameRequired;
        }

        if (laborCost <= 0)
        {
            return RepairTaskErrors.LaborCostInvalid;
        }

        if (!Enum.IsDefined(estimatedDurationInMins))
        {
            return RepairTaskErrors.DurationInvalid;
        }


        return new RepairTask(id, name.Trim(), laborCost, estimatedDurationInMins, repairTaskParts);
    }

    public Result<Updated> UpsertParts(List<RepairTaskPart> incomingParts)
    {
        // new validation was not exist in eng code
        if (incomingParts is null || incomingParts.Count == 0)
        {
            return RepairTaskErrors.PartsRequired;
        }

        // Q: ايه فايده الجزء ده ؟ // answer: https://chatgpt.com/s/t_6ab6cf5ead388191a34630fdb1649172
        if (HasDuplicateParts(incomingParts))
        {
            return RepairTaskErrors.DuplicatePart;
        }

        _repairTaskParts.RemoveAll(existing => incomingParts.All(p => p.PartId != existing.PartId));

        foreach (var incoming in incomingParts)
        {
            var existing = _repairTaskParts.FirstOrDefault(p => p.PartId == incoming.PartId);
            if (existing is null)
            {
                _repairTaskParts.Add(incoming);
            }
            else
            {
                var updatePartResult = existing.UpdateQuantity(incoming.QuantityRequired);
                if (updatePartResult.IsError)
                {
                    return updatePartResult.Errors;
                }
            }
        }

        return Result.Updated;
    }

    public Result<Updated> Update(string name, decimal laborCost, RepairDurationInMinutes estimatedDurationInMins)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return RepairTaskErrors.NameRequired;
        }

        if (laborCost <= 0 || laborCost > 10000)
        {
            return RepairTaskErrors.LaborCostInvalid;
        }

        if (!Enum.IsDefined(estimatedDurationInMins))
        {
            return RepairTaskErrors.DurationInvalid;
        }

        Name = name.Trim();
        LaborCost = laborCost;
        EstimatedDurationInMins = estimatedDurationInMins;

        return Result.Updated;
    }


    private static bool HasDuplicateParts(IEnumerable<RepairTaskPart> parts) // الشرح في سطر 83
    {
        return parts
            .GroupBy(p => p.PartId)
            .Any(g => g.Count() > 1);
    }
}