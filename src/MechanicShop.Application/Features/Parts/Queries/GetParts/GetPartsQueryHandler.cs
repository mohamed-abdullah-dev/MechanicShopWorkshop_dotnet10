using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Application.Features.Parts.Mappers;
using MechanicShop.Domain.Common.Results;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Parts.Queries.GetParts;

public class GetPartsQueryHandler(IAppDbContext context)
    : IRequestHandler<GetPartsQuery, Result<List<PartDto>>>
{
    private readonly IAppDbContext _context = context;
    public async Task<Result<List<PartDto>>> Handle(GetPartsQuery request, CancellationToken cancellationToken)
    {
        var parts = await _context.Parts
            .Select(PartMapper.ToDto)
            .ToListAsync(cancellationToken);

        return parts;
    }
}
