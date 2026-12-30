using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Positions.DTOs;

namespace SmaratHR.Application.Features.Positions.Queries.GetPositions;

public record GetPositionsQuery
    : IRequest<Result<List<PositionDto>>>;