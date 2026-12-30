using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Attendances.Errors;

namespace SmaratHR.Application.Features.Attendances.Commands.CheckOut;

public class CheckOutCommandHandler
    : IRequestHandler<CheckOutCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public CheckOutCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        CheckOutCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees
            .GetWithDetailsAsync(
                request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            return Result.Failure(
                AttendanceErrors.EmployeeNotFound);
        }

        if (employee.WorkShift is null || !employee.WorkShift.IsActive)
        {
            return Result.Failure(
                AttendanceErrors.WorkShiftNotAssigned);
        }

        var attendanceDate =
            DateOnly.FromDateTime(request.CheckOutTime);

        var attendance = await _unitOfWork.Attendances
            .GetEmployeeAttendanceByDateAsync(
                employee.Id,
                attendanceDate,
                cancellationToken);

        if (attendance is null)
        {
            return Result.Failure(
                AttendanceErrors.AttendanceNotFound);
        }

        if (attendance.CheckOutTime is not null)
        {
            return Result.Failure(
                AttendanceErrors.AlreadyCheckedOut);
        }

        if (attendance.CheckInTime is null)
        {
            return Result.Failure(
                AttendanceErrors.InvalidCheckOutTime);
        }

        if (request.CheckOutTime < attendance.CheckInTime.Value)
        {
            return Result.Failure(
                AttendanceErrors.InvalidCheckOutTime);
        }

        attendance.CheckOutTime = request.CheckOutTime;

        // =====================================
        // Working Hours
        // =====================================

        attendance.WorkingHours = Math.Round(
            (decimal)(attendance.CheckOutTime.Value -
                      attendance.CheckInTime.Value).TotalHours,
            2);

        // =====================================
        // Late Minutes
        // =====================================

        var shiftStart =
            attendance.Date.ToDateTime(employee.WorkShift.StartTime);

        var allowedCheckIn =
            shiftStart.AddMinutes(employee.WorkShift.GracePeriodMinutes);

        attendance.LateMinutes =
            attendance.CheckInTime.Value > allowedCheckIn
                ? (int)(attendance.CheckInTime.Value - allowedCheckIn).TotalMinutes
                : 0;

        // =====================================
        // Overtime Hours
        // =====================================

        var shiftEnd =
            attendance.Date.ToDateTime(employee.WorkShift.EndTime);

        attendance.OvertimeMinutes =
    attendance.CheckOutTime.Value > shiftEnd
        ? (int)(attendance.CheckOutTime.Value - shiftEnd).TotalMinutes
        : 0;

        _unitOfWork.Attendances.Update(attendance);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}