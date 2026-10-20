using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Parts;

namespace MechanicShop.Application.Features.RepairTasks.Mappers;

public static class RepairTaskMapper
{
    public static RepairTaskDto ToDto(this RepairTask entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new RepairTaskDto
        {
            RepairTaskId = entity.Id,
            Name = entity.Name!,
            LaborCost = entity.LaborCost,
            TotalCost = entity.TotalCost,
            EstimatedDurationInMins = entity.EstimatedDurationInMins,
            Parts = entity.RepairTaskParts.ToList().ConvertAll(ToDto)
        };
    }

    public static List<RepairTaskDto> ToDtos(this IEnumerable<RepairTask> entities)
    {
        return [.. entities.Select(e => e.ToDto())];
    }

    public static RepairTaskPartDto ToDto(this RepairTaskPart entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new RepairTaskPartDto
        {
            PartId = entity.PartId,
            Name = entity.Part.Name,
            UnitCostSnapshot = entity.UnitCostSnapshot,
            QuantityRequired = entity.QuantityRequired
        };
    }

    public static List<RepairTaskPartDto> ToDtos(this IEnumerable<RepairTaskPart> entities)
    {
        return [.. entities.Select(e => e.ToDto())];
    }
}