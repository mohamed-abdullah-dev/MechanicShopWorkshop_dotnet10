using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Workorders.Events;

public sealed class WorkOrderCompleted(Guid workOrderId) : DomainEvent
{
    public Guid WorkOrderId { get; } = workOrderId;
}