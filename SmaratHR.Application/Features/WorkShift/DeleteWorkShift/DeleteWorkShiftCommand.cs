using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.WorkShifts.Commands.DeleteWorkShift;

public sealed record DeleteWorkShiftCommand(
    int Id)
    : IRequest<Result>;