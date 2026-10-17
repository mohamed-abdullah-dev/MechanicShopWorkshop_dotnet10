using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Application.Features.Parts.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace MechanicShop.Application.Features.Parts.Commands.UpdatePart;

public class UpdatePartCommandHandler(IAppDbContext context, HybridCache cache)
    : IRequestHandler<UpdatePartCommand, Result<Updated>>
{
    private readonly HybridCache _cache = cache;
    private readonly IAppDbContext _context = context;
    public async Task<Result<Updated>> Handle(UpdatePartCommand request, CancellationToken cancellationToken)
    {
        var part = await _context.Parts.FindAsync([request.PartId], cancellationToken);

        if (part is null)
        {
            return ApplicationErrors.PartNotFound;
        }

        var nameExists = await _context.Parts.AnyAsync(
                    p => p.Name == request.Name && p.Id != request.PartId,
                    cancellationToken);

        if (nameExists)
        {
            return PartErrors.NameAlreadyExists;
        }

        var updatePartResult = part.Update(
            request.Name,
            request.Cost,
            request.ReorderThreshold);

        if (updatePartResult.IsError)
        {
            return updatePartResult.Errors;
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _cache.RemoveByTagAsync("part", cancellationToken);

        return Result.Updated;
    }
}