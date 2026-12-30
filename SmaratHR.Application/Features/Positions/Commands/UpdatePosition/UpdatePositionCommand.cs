using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Positions.Commands.UpdatePosition;

public record UpdatePositionCommand(
    int Id,
    string Name,
    string? Description,
    int DepartmentId
) : IRequest<Result>;