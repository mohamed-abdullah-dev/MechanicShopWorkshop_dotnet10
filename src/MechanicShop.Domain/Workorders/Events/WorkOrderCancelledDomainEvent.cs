using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Workorders.Events;

public sealed class WorkOrderCancelledDomainEvent(Guid WorkOrderId, DateTimeOffset CancelledAt)
    : DomainEvent
{
    public Guid WorkOrderId { get; } = WorkOrderId;
    public DateTimeOffset CancelledAt { get; } = CancelledAt;
}