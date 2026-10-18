using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Application.Features.Parts.Queries.GetPartsById;

public record GetPartByIdQuery(Guid PartId) : ICachedQuery<Result<PartDto>>
{
    public string CacheKey => $"part_{PartId}";
    public string[] Tags => ["part"];
    public TimeSpan Expiration => TimeSpan.FromHours(10);
}
