using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;
using MechanicShop.Domain.Parts;

namespace MechanicShop.Tests.Common.RepaireTasks;

public static class RepairTaskFactory
{
    public static Result<RepairTask> CreateRepairTask(
        Guid? id = null,
        string? name = null,
        decimal? laborCost = null,
        RepairDurationInMinutes? repairDurationInMinutes = null,
        List<RepairTaskPart>? parts = null)
    {
        var repairTaskId = id ?? Guid.NewGuid();
        return RepairTask.Create(
            repairTaskId,
            name ?? "Brake Inspection",
            laborCost ?? 100,
            repairDurationInMinutes ?? RepairDurationInMinutes.Min30,
            parts ?? [RepairTaskPart.Create(repairTaskId, Part.Create(Guid.NewGuid(), "Brake Pads", 50, 1, 10).Value, 1).Value]);
    }
}
