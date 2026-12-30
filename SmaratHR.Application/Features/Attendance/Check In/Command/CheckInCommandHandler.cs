using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Attendances.Errors;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Attendances.Commands.CheckIn;

public class CheckInCommandHandler
    : IRequestHandler<CheckInCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public CheckInCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        CheckInCommand request,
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
            DateOnly.FromDateTime(request.CheckInTime);

        var exists = await _unitOfWork.Attendances
            .ExistsAsync(
                employee.Id,
                attendanceDate,
                cancellationToken);

        if (exists)
        {
            return Result.Failure(
                AttendanceErrors.AlreadyCheckedIn);
        }

        var attendance = new Attendance
        {
            EmployeeId = employee.Id,
            Date = attendanceDate,
            CheckInTime = request.CheckInTime,
            Status = AttendanceStatus.Present
        };

        await _unitOfWork.Attendances
            .AddAsync(
                attendance,
                cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}