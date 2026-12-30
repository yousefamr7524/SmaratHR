using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Positions.Commands.DeletePosition;

public record DeletePositionCommand(
    int Id
) : IRequest<Result>;