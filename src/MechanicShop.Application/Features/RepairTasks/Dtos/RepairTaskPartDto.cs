namespace MechanicShop.Application.Features.RepairTasks.Dtos;

public class RepairTaskPartDto
{
    public Guid PartId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int QuantityRequired { get; set; }
    public decimal UnitCostSnapshot { get; set; }
}