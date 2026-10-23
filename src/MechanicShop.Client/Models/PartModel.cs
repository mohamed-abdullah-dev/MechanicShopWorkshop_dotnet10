namespace MechanicShop.Client.Models;

public class PartModel
{
    public Guid PartId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitCostSnapshot { get; set; }
    public int QuantityRequired { get; set; }
}