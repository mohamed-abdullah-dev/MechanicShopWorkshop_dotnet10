using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Workorders.Events;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Parts.EventHandlers;

public class WorkOrderStartedDomainEventHandler(
    ILogger<WorkOrderStartedDomainEventHandler> logger,
    IAppDbContext context)
    : INotificationHandler<WorkOrderStartedDomainEvent>
{
    private readonly ILogger<WorkOrderStartedDomainEventHandler> _logger = logger;
    private readonly IAppDbContext _context = context;

    public async Task Handle(WorkOrderStartedDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deducting parts for WorkOrder {WorkOrderId}", notification.WorkOrderId);

        var workOrder = await _context.WorkOrders
            .Include(w => w.RepairTasks)
            .ThenInclude(rt => rt.RepairTaskParts)
            .FirstOrDefaultAsync(w => w.Id == notification.WorkOrderId, cancellationToken);

        if (workOrder is null)
        {
            _logger.LogError("WorkOrder with Id '{WorkOrderId}' does not exist.", notification.WorkOrderId);
            return;
        }

        var partsNeeded = workOrder.RepairTasks
            .SelectMany(rt => rt.RepairTaskParts)
            .GroupBy(p => p.PartId)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.QuantityRequired));

        if (!partsNeeded.Any())
        {
            return;
        }

        var partIds = partsNeeded.Keys.ToList();
        var parts = await _context.Parts
            .Where(p => partIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        foreach (var part in parts)
        {
            if (partsNeeded.TryGetValue(part.Id, out var quantity))
            {
                var result = part.DeductStock(quantity);
                if (result.IsError)
                {
                    logger.LogError("Insufficient stock for Part {PartId}", part.Id);
                    throw new InvalidOperationException($"Insufficient stock for part '{part.Name}'. Cannot start WorkOrder.");
                }
            }
        }
    }
}