// شويه اسئله واجابات جمليه (مش طوال)
// https://chatgpt.com/s/t_6ac4026ca5488191a2452fba4afa3f0c
// https://chatgpt.com/s/t_6ac402b6318c8191832a50d9ac87bb6f
// https://chatgpt.com/s/t_6ac402cf001c8191af18f857a3c7ad74
using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Workorders.Events;

public sealed class WorkOrderCompleted(Guid workOrderId) : DomainEvent
{
    public Guid WorkOrderId { get; } = workOrderId;
}