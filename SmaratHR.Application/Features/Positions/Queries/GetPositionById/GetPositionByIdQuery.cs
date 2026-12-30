using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Positions.DTOs;

namespace SmaratHR.Application.Features.Positions.Queries.GetPositionById;

public record GetPositionByIdQuery(
    int Id
) : IRequest<Result<PositionDto>>;