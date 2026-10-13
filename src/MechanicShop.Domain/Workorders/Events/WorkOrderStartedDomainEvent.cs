using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Workorders.Events;

public sealed class WorkOrderStartedDomainEvent(Guid WorkOrderId, DateTimeOffset StartedAt)
     : DomainEvent
{
    public Guid WorkOrderId { get; } = WorkOrderId;
    public DateTimeOffset StartedAt { get; } = StartedAt;
}