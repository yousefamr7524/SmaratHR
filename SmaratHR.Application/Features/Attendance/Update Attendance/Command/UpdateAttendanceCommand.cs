using MediatR;
using SmaratHR.Application.Common.Results;

public sealed record UpdateAttendanceCommand(
    int AttendanceId,
    DateTime CheckInTime,
    DateTime? CheckOutTime)
    : IRequest<Result>;