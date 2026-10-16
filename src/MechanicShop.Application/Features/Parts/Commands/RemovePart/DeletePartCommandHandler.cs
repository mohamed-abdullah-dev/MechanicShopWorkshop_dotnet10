using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Application.Features.Parts.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace MechanicShop.Application.Features.Parts.Commands.RemovePart;

public class DeletePartCommandHandler(IAppDbContext context , HybridCache cache)
    : IRequestHandler<DeletePartCommand, Result<Deleted>>
{
    private readonly HybridCache _cache = cache;
    private readonly IAppDbContext _context = context;
    public async Task<Result<Deleted>> Handle(DeletePartCommand request, CancellationToken ct)
    {
        var isPartInUse = await _context.RepairTasks
            .AnyAsync(rt => rt.RepairTaskParts.Any(rtp => rtp.PartId == request.PartId), ct);

        if (isPartInUse)
        {
            return PartErrors.PartInUse;
        }

        var part = await _context.Parts.FindAsync([request.PartId], ct);
        if(part is null)
        {
            return ApplicationErrors.PartNotFound;
        }

        _context.Parts.Remove(part);
        await _context.SaveChangesAsync(ct);

        await _cache.RemoveByTagAsync("part", ct);

        return Result.Deleted;
    }
}