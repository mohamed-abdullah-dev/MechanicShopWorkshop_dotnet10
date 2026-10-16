using System;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Parts.Commands.RemovePart;

public record DeletePartCommand(Guid PartId) : IRequest<Result<Deleted>>;

