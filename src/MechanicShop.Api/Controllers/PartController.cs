using System.Threading;
using Asp.Versioning;

using MechanicShop.Application.Features.Parts.Commands.CreatePart;
using MechanicShop.Application.Features.Parts.Commands.RemovePart;
using MechanicShop.Application.Features.Parts.Commands.RestockPart;
using MechanicShop.Application.Features.Parts.Commands.UpdatePart;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Application.Features.Parts.Queries.GetParts;
using MechanicShop.Application.Features.Parts.Queries.GetPartsById;
using MechanicShop.Contracts.Requests.Parts;
using MechanicShop.Domain.Identity;
using MechanicShop.Domain.Parts;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace MechanicShop.Api.Controllers;

[Route("api/v{version:apiVersion}/parts")]
[ApiVersion("1.0")]
[Authorize]
public class PartController(ISender sender) : ApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<PartDto>), StatusCodes.Status200OK )]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError )]
    [EndpointSummary("Retrieves a list of parts.")]
    [EndpointDescription("Returns all parts in the inventory.")]
    [EndpointName("GetParts")]
    [MapToApiVersion("1.0")]
    [ProducesDefaultResponseType] 
    [OutputCache(Duration = 60)]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var result = await sender.Send(new GetPartsQuery(), ct);

        return result.Match(
            response => Ok(response),
            errors => Problem(errors));
    }

    [HttpGet("{partId:guid}", Name = "GetPartById")]
    [ProducesResponseType(typeof(PartDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Retrieves a part by ID.")]
    [EndpointDescription("Returns detailed information about the specified part if found.")]
    [EndpointName("GetPartById")]
    [MapToApiVersion("1.0")]
    [OutputCache(Duration = 60)]
    public async Task<IActionResult> GetById(Guid partId, CancellationToken ct)
    {
        var result = await sender.Send( new GetPartByIdQuery(partId), ct);

        return result.Match(
            response => Ok(response),
            Problem
        );
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Manager))]
    [ProducesResponseType(typeof(PartDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Creates a new part.")]
    [EndpointDescription("Adds a new part to the inventory.")]
    [EndpointName("CreatePart")]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> Create([FromBody] CreatePartRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new CreatePartCommand(
                request.Name,
                request.Cost,
                request.StockQuantity,
                request.ReorderThreshold), ct);

        return result.Match(
            response => CreatedAtRoute(
                routeName: "GetPartById",
                routeValues: new { version = "1.0", partId = response.PartId },
                value: response),
            Problem);
    }

    [HttpPut("{partId:guid}")]
    [Authorize(Roles = nameof(Role.Manager))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Updates an existing part.")]
    [EndpointDescription("Updates a part's properties (excluding stock).")]
    [EndpointName("UpdatePart")]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> Update(Guid partId, [FromBody] UpdatePartRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new UpdatePartCommand(
            partId,
            request.Name,
            request.Cost,
            request.ReorderThreshold), ct);

        return result.Match(
            _ => NoContent(),
            Problem);
    }

    [HttpPut("{partId:guid}/restock")]
    [Authorize(Roles = nameof(Role.Manager))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Restocks a part.")]
    [EndpointDescription("Increases the stock quantity of a part.")]
    [EndpointName("RestockPart")]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> Restock(Guid partId, [FromBody] RestockPartRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new RestockPartCommand(
                partId,
                request.Quantity), ct);

        return result.Match(
            _ => NoContent(),
            Problem);
    }

    [HttpDelete("{partId:guid}")]
    [Authorize(Roles = nameof(Role.Manager))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [EndpointSummary("Removes a part.")]
    [EndpointDescription("Deletes the specified part from the inventory.")]
    [EndpointName("RemovePart")]
    [MapToApiVersion("1.0")]
    public async Task<IActionResult> Delete(Guid partId, CancellationToken ct)
    {
        var result = await sender.Send(new DeletePartCommand(partId), ct);

        return result.Match(
            _ => NoContent(),
            Problem);
    }
}