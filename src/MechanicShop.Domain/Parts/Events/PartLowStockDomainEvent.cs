using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Parts.Events;

public sealed class PartLowStockDomainEvent : DomainEvent
{
    public Guid PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    // public string PartName { get; set; } = null!;
    // Q: ايه الفرق بين الطريقه دي والطريقه اللي فوقها ؟
    // answer: https://chatgpt.com/s/t_6ab475371dc881918e7134500f11d72d
    public int CurrentStockQuantity { get; set; }
    public int ReorderThreshold { get; set; }
}