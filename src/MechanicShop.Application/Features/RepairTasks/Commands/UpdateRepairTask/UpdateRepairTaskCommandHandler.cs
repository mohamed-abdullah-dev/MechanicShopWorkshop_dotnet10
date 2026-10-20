using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks.Parts;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask;

public class UpdateRepairTaskCommandHandler(
    ILogger<UpdateRepairTaskCommandHandler> logger,
    IAppDbContext context,
    HybridCache cache
    )
    : IRequestHandler<UpdateRepairTaskCommand, Result<Updated>>
{
    private readonly ILogger<UpdateRepairTaskCommandHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly HybridCache _cache = cache;

    public async Task<Result<Updated>> Handle(UpdateRepairTaskCommand command, CancellationToken ct)
    {
        var repairTask = await _context.RepairTasks
            .Include(rt => rt.RepairTaskParts)
            .FirstOrDefaultAsync(rt => rt.Id == command.RepairTaskId, ct);

        if (repairTask is null)
        {
            _logger.LogWarning("RepairTask {RepairTaskId} not found for update.", command.RepairTaskId);

            return ApplicationErrors.RepairTaskNotFound;
        }

        var partIds = command.Parts
            .Select(p => p.PartId)
            .Distinct()
            .ToList();

        var parts = await _context.Parts
            .Where(p => partIds.Contains(p.Id))
            .ToListAsync(ct);

        if ( parts.Count != partIds.Count)
        {
            _logger.LogWarning("One or more parts not found while updating RepairTask {RepairTaskId}.", command.RepairTaskId);

            return ApplicationErrors.PartNotFound;
        }

        var partsDictionary = parts.ToDictionary(p => p.Id, p => p);

        var incomingParts = new List<RepairTaskPart>();

        foreach (var p in command.Parts)
        {
            var part = partsDictionary[p.PartId];

            var createPartResult = RepairTaskPart.Create(repairTask.Id, part, p.QuantityRequired);
            if (createPartResult.IsError)
            {
                return createPartResult.Errors;
            }

            incomingParts.Add(createPartResult.Value);
        }

        var updateRepairTaskResult = repairTask.Update(command.Name, command.LaborCost, command.EstimatedDurationInMins);

        if (updateRepairTaskResult.IsError)
        {
            return updateRepairTaskResult.Errors;
        }

        var upsertPartsResult = repairTask.UpsertParts(incomingParts);

        if (upsertPartsResult.IsError)
        {
            return upsertPartsResult.Errors;
        }

        await _context.SaveChangesAsync(ct); // The database operation was expected to affect 1 row(s), but actually affected 0 row(s);

        await _cache.RemoveByTagAsync("repair-task", ct);

        return Result.Updated;
    }
}