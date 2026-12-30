using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Attendances.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Attendances.Commands.UpdateAttendance;

public class UpdateAttendanceCommandHandler
    : IRequestHandler<UpdateAttendanceCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAttendanceCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        var attendance = await _unitOfWork.Attendances
            .GetByIdAsync(
                request.AttendanceId,
                cancellationToken);

        if (attendance is null)
        {
            return Result.Failure(
                AttendanceErrors.AttendanceNotFound);
        }

        attendance.CheckInTime = request.CheckInTime;
        attendance.CheckOutTime = request.CheckOutTime;

        attendance.WorkingHours = 0;
        attendance.LateMinutes = 0;
        attendance.OvertimeMinutes = 0;

        if (attendance.CheckOutTime.HasValue)
        {
            attendance.WorkingHours = Math.Round(
                (decimal)(attendance.CheckOutTime.Value - attendance.CheckInTime!.Value).TotalHours,
                2);
        }

        var officialStart =
            attendance.Date.ToDateTime(new TimeOnly(9, 0));

        var officialEnd =
            attendance.Date.ToDateTime(new TimeOnly(17, 0));

        if (attendance.CheckInTime > officialStart)
        {
            attendance.LateMinutes =
                (int)(attendance.CheckInTime.Value - officialStart).TotalMinutes;
        }

        if (attendance.CheckOutTime.HasValue &&
            attendance.CheckOutTime > officialEnd)
        {
            attendance.OvertimeMinutes =
                (int)(attendance.CheckOutTime.Value - officialEnd).TotalMinutes;
        }

        attendance.Status =
            attendance.LateMinutes > 0
                ? AttendanceStatus.Late
                : AttendanceStatus.Present;

        _unitOfWork.Attendances.Update(attendance);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}