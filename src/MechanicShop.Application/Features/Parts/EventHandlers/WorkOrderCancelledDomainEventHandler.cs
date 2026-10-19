using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Workorders.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Parts.EventHandlers;

public class WorkOrderCancelledDomainEventHandler(
    IAppDbContext context,
    ILogger<WorkOrderCancelledDomainEventHandler> logger)
    : INotificationHandler<WorkOrderCancelledDomainEvent>
{
    private readonly IAppDbContext _context = context;
    private readonly ILogger<WorkOrderCancelledDomainEventHandler> _logger = logger;

    public async Task Handle(WorkOrderCancelledDomainEvent notification, CancellationToken cancellationToken)
    {
        var workOrder = await _context.WorkOrders
            .Include(w => w.RepairTasks)
            .ThenInclude(rt => rt.RepairTaskParts)
            .FirstOrDefaultAsync(w => w.Id == notification.WorkOrderId, cancellationToken);

        if (workOrder is null)
        {
            _logger.LogError("WorkOrder with Id '{WorkOrderId}' does not exist.", notification.WorkOrderId);
            return;
        }

        var partsToReturn = workOrder.RepairTasks
            .SelectMany(rt => rt.RepairTaskParts)
            .GroupBy(p => p.PartId)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.QuantityRequired));

        if (!partsToReturn.Any()) return;

        var partIds = partsToReturn.Keys.ToList();
        var parts = await _context.Parts
            .Where(p => partIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        foreach (var part in parts)
        {
            if (partsToReturn.TryGetValue(part.Id, out var quantity))
            {
                var result = part.Restock(quantity);
                if (result.IsError)
                {
                    _logger.LogCritical(
                    "Inventory Alert: Failed to restock {Quantity} of Part '{PartName}' (Id: {PartId}) during WorkOrder {WorkOrderId} cancellation. Reason: {ErrorDescription}", 
                    quantity, part.Name, part.Id, notification.WorkOrderId, result.TopError.Description);
                }
                else
                {
                    _logger.LogInformation("Restocked {Quantity} of Part {PartId} because WorkOrder was cancelled.", quantity, part.Id);
                }
            }
        }
    }
}