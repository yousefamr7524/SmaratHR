using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.WorkShifts.Commands.CreateWorkShift;

public sealed record CreateWorkShiftCommand(
    string Name,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int GracePeriodMinutes)
    : IRequest<Result<int>>;