// شويه اسئله واجابات جمليه (مش طوال)
// https://chatgpt.com/s/t_6ac4026ca5488191a2452fba4afa3f0c
// https://chatgpt.com/s/t_6ac402b6318c8191832a50d9ac87bb6f
// https://chatgpt.com/s/t_6ac402cf001c8191af18f857a3c7ad74

using MechanicShop.Domain.Common;
namespace MechanicShop.Domain.Workorders.Events;

public sealed class WorkOrderCancelledDomainEvent(Guid WorkOrderId, DateTimeOffset CancelledAt)
    : DomainEvent
{
    public Guid WorkOrderId { get; } = WorkOrderId;
    public DateTimeOffset CancelledAt { get; } = CancelledAt;
}
// زي ما قلنا قبل كدا استخدام ال primary constructor مع ال class ف المتغيرات بتاعت الكونستراكتور بتكون برايفت ومحدش يقر يشوفها من برا 
// ف علشان كدا ضفنا ال 2 public properties دول