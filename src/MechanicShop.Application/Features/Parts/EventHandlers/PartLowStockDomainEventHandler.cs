using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Identity;
using MechanicShop.Domain.Parts.Events;

using MediatR;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Parts.EventHandlers;

public class PartLowStockDomainEventHandler(
    ILogger<PartLowStockDomainEventHandler> logger,
    INotificationService notificationService,
    IIdentityService identityService) 
    : INotificationHandler<PartLowStockDomainEvent>
{
    private readonly ILogger<PartLowStockDomainEventHandler> _logger = logger;
    private readonly INotificationService _notificationService = notificationService;
    private readonly IIdentityService _identityService = identityService;

    public async Task Handle(PartLowStockDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogWarning(
            "Low Stock Alert: Part '{PartName}' (Id: {PartId}) has dropped to {CurrentStock} (Threshold: {Threshold}).",
            notification.PartName,
            notification.PartId,
            notification.CurrentStockQuantity,
            notification.ReorderThreshold);

        var managerEmails = await _identityService.GetUsersEmailsInRoleAsync(nameof(Role.Manager));

        foreach (var email in managerEmails)
        {
            await _notificationService.SendEmailAsync(email, cancellationToken);
        }
    }
}