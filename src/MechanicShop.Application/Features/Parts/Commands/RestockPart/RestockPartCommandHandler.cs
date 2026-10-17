using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.Extensions.Caching.Hybrid;

namespace MechanicShop.Application.Features.Parts.Commands.RestockPart;

public class RestockPartCommandHandler(IAppDbContext context, HybridCache cache)
    : IRequestHandler<RestockPartCommand, Result<Updated>>
{
    private readonly IAppDbContext _context = context;
    private readonly HybridCache _cache = cache;

    public async Task<Result<Updated>> Handle(RestockPartCommand request, CancellationToken cancellationToken)
    {
        var part = await _context.Parts.FindAsync([request.PartId], cancellationToken);

        if(part is null)
        {
            return ApplicationErrors.PartNotFound;
        }

        var restockPartResult = part.Restock(request.Quantity);

        if(restockPartResult.IsError)
        {
            return restockPartResult.Errors;
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _cache.RemoveByTagAsync("part", cancellationToken);

        return Result.Updated;
    }
}
