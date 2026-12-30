using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Attendances.Commands.DeleteAttendance;

public sealed record DeleteAttendanceCommand(
    int AttendanceId)
    : IRequest<Result>;