using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Positions.Commands.CreatePosition;

public record CreatePositionCommand(
    string Name,
    string? Description,
    int DepartmentId
) : IRequest<Result<int>>;