using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.WorkShifts.Commands.UpdateWorkShift;

public sealed record UpdateWorkShiftCommand(
    int Id,
    string Name,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int GracePeriodMinutes,
    bool IsActive)
    : IRequest<Result>;