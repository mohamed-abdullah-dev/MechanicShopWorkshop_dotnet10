using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Application.Features.Parts.Mappers;
using MechanicShop.Application.Features.Parts.Queries.GetPartsById;
using MechanicShop.Domain.Common.Results;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Parts.Queries.GetPartById;

public class GetPartByIdQueryHandler(
    IAppDbContext context,
    ILogger<GetPartByIdQueryHandler> logger)
    : IRequestHandler<GetPartByIdQuery, Result<PartDto>>
{
    private readonly IAppDbContext _context = context;
    private readonly ILogger<GetPartByIdQueryHandler> _logger = logger;

    public async Task<Result<PartDto>> Handle(GetPartByIdQuery request, CancellationToken cancellationToken)
    {
        var part = await _context.Parts
            .Where(p => p.Id == request.PartId)
            .Select(PartMapper.ToDto)
            .FirstOrDefaultAsync(cancellationToken);

        if( part is null)
        {
            _logger.LogWarning("Part with id {PartId} was not found", request.PartId);

            return ApplicationErrors.PartNotFound;
        }

        return part;
    }
}
