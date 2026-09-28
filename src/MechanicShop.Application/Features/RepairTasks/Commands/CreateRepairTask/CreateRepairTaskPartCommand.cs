namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public sealed record CreateRepairTaskPartCommand(
    Guid PartId,
    int QuantityRequired
); // Q: ليه لم نحتاج :IRequest<Result<RepairTaskPartDto>> هنا؟
// gpt answer: إجابته: لأنه مش MediatR command مستقل؛ ده مجرد child request بيتجمع داخل CreateRepairTaskCommand. وده تصميمنا المقصود.