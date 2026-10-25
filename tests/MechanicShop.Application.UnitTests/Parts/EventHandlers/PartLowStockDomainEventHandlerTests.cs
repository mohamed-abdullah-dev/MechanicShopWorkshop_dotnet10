using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.EventHandlers;
using MechanicShop.Domain.Identity;
using MechanicShop.Domain.Parts.Events;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace MechanicShop.Application.UnitTests.Parts.EventHandlers;

public class PartLowStockDomainEventHandlerTests
{
    private readonly ILogger<PartLowStockDomainEventHandler> _logger = Substitute.For<ILogger<PartLowStockDomainEventHandler>>();
    private readonly INotificationService _notificationService = Substitute.For<INotificationService>();
    private readonly IIdentityService _identityService = Substitute.For<IIdentityService>();
    private readonly PartLowStockDomainEventHandler _handler;

    public PartLowStockDomainEventHandlerTests()
    {
        _handler = new PartLowStockDomainEventHandler(_logger, _notificationService, _identityService);
    }

    [Fact]
    public async Task Handle_WhenManagersExist_ShouldSendEmailToAllManagers()
    {
        // Arrange
        var domainEvent = new PartLowStockDomainEvent
        {
            PartId = Guid.NewGuid(),
            PartName = "Brake Pads",
            CurrentStockQuantity = 2,
            ReorderThreshold = 5
        };

        var managerEmails = new List<string>
        {
            "manager1@mechanicshop.com",
            "manager2@mechanicshop.com"
        };

        _identityService.GetUsersEmailsInRoleAsync(nameof(Role.Manager))
            .Returns(managerEmails);

        var cancellationToken = TestContext.Current.CancellationToken;

        // Act
        await _handler.Handle(domainEvent, cancellationToken);

        // Assert
        await _identityService.Received(1).GetUsersEmailsInRoleAsync(nameof(Role.Manager));

        foreach (var email in managerEmails)
        {
            await _notificationService.Received(1).SendEmailAsync(email, cancellationToken);
        }
    }

    [Fact]
    public async Task Handle_WhenNoManagersExist_ShouldNotSendAnyEmails()
    {
        // Arrange
        var domainEvent = new PartLowStockDomainEvent
        {
            PartId = Guid.NewGuid(),
            PartName = "Spark Plug",
            CurrentStockQuantity = 1,
            ReorderThreshold = 3
        };

        _identityService.GetUsersEmailsInRoleAsync(nameof(Role.Manager))
            .Returns([]);

        // Act
        await _handler.Handle(domainEvent, TestContext.Current.CancellationToken);

        // Assert
        await _identityService.Received(1).GetUsersEmailsInRoleAsync(nameof(Role.Manager));
        await _notificationService.DidNotReceiveWithAnyArgs().SendEmailAsync(default!, default);
    }
}
