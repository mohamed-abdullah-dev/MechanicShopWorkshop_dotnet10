using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Application.Features.Parts.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Parts;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace MechanicShop.Application.Features.Parts.Commands.CreatePart;

public class CreatePartCommandHandler(IAppDbContext context , HybridCache cache)
    : IRequestHandler<CreatePartCommand, Result<PartDto>>
{

    private readonly HybridCache _cache = cache;
    private readonly IAppDbContext _context = context;
    public async Task<Result<PartDto>> Handle(CreatePartCommand request, CancellationToken cancellationToken)
    {
        var nameExists = await _context.Parts.AnyAsync(p => p.Name == request.Name, cancellationToken);
        if (nameExists)
        {
            return PartErrors.NameAlreadyExists;
        }

        var createPartResult = Part.Create(
            Guid.NewGuid(),
            request.Name,
            request.Cost,
            request.StockQuantity,
            request.ReorderThreshold);

        if (createPartResult.IsError)
        {
            return createPartResult.Errors;
        }

        _context.Parts.Add(createPartResult.Value);
        await _context.SaveChangesAsync(cancellationToken);

        await _cache.RemoveByTagAsync("part", cancellationToken);

        var part = createPartResult.Value;
        return part.MapToDto();
    }
}