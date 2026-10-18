using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Application.Features.Parts.Queries.GetParts;

public record GetPartsQuery : ICachedQuery<Result<List<PartDto>>>
{
    public string CacheKey => "parts";

    public string[] Tags => ["part"];
    public TimeSpan Expiration => TimeSpan.FromMinutes(10);
}