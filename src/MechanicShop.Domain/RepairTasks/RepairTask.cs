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
        _repairTaskParts = [.. repairTaskParts];
    }

    public static Result<RepairTask> Create(
        Guid id,
        string name,
        decimal laborCost,
        RepairDurationInMinutes estimatedDurationInMins,
        List<RepairTaskPart> repairTaskParts)
    {
        if (repairTaskParts is null || repairTaskParts.Count == 0)
        {
            return RepairTaskErrors.PartsRequired;
        }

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
        if (incomingParts is null || incomingParts.Count == 0)
        {
            return RepairTaskErrors.PartsRequired;
        }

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

    private static bool HasDuplicateParts(IEnumerable<RepairTaskPart> parts)
    {
        return parts
            .GroupBy(p => p.PartId)
            .Any(g => g.Count() > 1);
    }
}