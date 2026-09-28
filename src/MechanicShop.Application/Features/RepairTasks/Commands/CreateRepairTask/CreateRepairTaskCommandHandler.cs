using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Application.Features.RepairTasks.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Parts;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;

public class CreateRepairTaskCommandHandler(
    ILogger<CreateRepairTaskCommandHandler> logger,
    IAppDbContext context,
    HybridCache cache
    )
    : IRequestHandler<CreateRepairTaskCommand, Result<RepairTaskDto>>
{
    private readonly ILogger<CreateRepairTaskCommandHandler> _logger = logger;
    private readonly IAppDbContext _context = context;
    private readonly HybridCache _cache = cache;

    public async Task<Result<RepairTaskDto>> Handle(CreateRepairTaskCommand command, CancellationToken ct)
    {
        var nameExists = await _context.RepairTasks
           .AnyAsync(p => EF.Functions.Like(p.Name, command.Name), ct);

        if (nameExists)
        {
            _logger.LogWarning("Duplicate repair task name '{RepairTaskName}'.", command.Name);

            return RepairTaskErrors.DuplicateName;
        }

        // collect all part ids that user sent // example: Parts = [ { PartId: 1, QuantityRequired: 2 }, { PartId: 2, QuantityRequired: 3 } ]
        var partIds = command.Parts.Select(p => p.PartId).Distinct().ToList();

        var parts = await _context.Parts // get all parts from database that match the part ids sent by user
            .Where(p => partIds.Contains(p.Id))
            .ToListAsync(ct);

        if (parts.Count != partIds.Count)
        {
            _logger.LogWarning("One or more parts not found. PartIds: {PartIds}.", string.Join(", ", partIds));

            return ApplicationErrors.PartNotFound;
        }

        // from this line to line 82 is for creating the RepairTaskParts

        // بتحول اللستة اللي رجعت من الداتابيز لـ "قاموس" (Key-Value) بحيث الـ Key يكون الـ PartId والـ Value تكون القطعة نفسها Part
        // ليه؟ عشان في الخطوة الجاية (الـ foreach) لما نعوز نجيب بيانات القطعة، هنجيبها بـ partsById[id] في وقت O(1) (لحظياً)، بدل ما نستخدم .FirstOrDefault() اللي هيفضل يلف على اللستة كلها ويكون أبطأ في الأداء O(N).
        var partsById = parts.ToDictionary(p => p.Id);

        var repairTaskId = Guid.NewGuid();

        var repairTaskParts = new List<RepairTaskPart>();

        foreach (var requestPart in command.Parts)
        {
            var part = partsById[requestPart.PartId]; // search for the part in the dictionary by its ID

            var createRepairTaskPartResult = RepairTaskPart.Create(
                repairTaskId,
                part,
                requestPart.QuantityRequired);

            if (createRepairTaskPartResult.IsError)
            {
                _logger.LogWarning("Failed to create repair task part for PartId: {PartId}. Error: {Error}.", requestPart.PartId, createRepairTaskPartResult.Errors.First().Message);

                return createRepairTaskPartResult.Errors;
            }

            repairTaskParts.Add(createRepairTaskPartResult.Value); // add the successfully created RepairTaskPart to the list
        }

        var createRepairTaskResult = RepairTask.Create(
                    id: repairTaskId,
                    name: command.Name!,
                    laborCost: command.LaborCost,
                    estimatedDurationInMins: command.EstimatedDurationInMins!.Value,
                    repairTaskParts: repairTaskParts);

        if (createRepairTaskResult.IsError)
        {
            return createRepairTaskResult.Errors;
        }

        var repairTask = createRepairTaskResult.Value;

        _context.RepairTasks.Add(repairTask);

        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("repair-task", ct);

        return repairTask.ToDto();
    }
}