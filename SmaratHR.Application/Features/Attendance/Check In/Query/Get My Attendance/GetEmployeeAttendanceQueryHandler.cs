using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Attendances.Errors;

namespace SmaratHR.Application.Features.Attendances.Queries.GetEmployeeAttendance;

public class GetEmployeeAttendanceQueryHandler
    : IRequestHandler<GetEmployeeAttendanceQuery, Result<List<GetEmployeeAttendanceResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeeAttendanceQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetEmployeeAttendanceResponse>>> Handle(
        GetEmployeeAttendanceQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees
            .GetByIdAsync(
                request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            return Result.Failure<List<GetEmployeeAttendanceResponse>>(
                AttendanceErrors.EmployeeNotFound);
        }

        var attendances = await _unitOfWork.Attendances
            .GetEmployeeAttendancesAsync(
                request.EmployeeId,
                cancellationToken);

        var response = attendances
            .Select(x => new GetEmployeeAttendanceResponse
            {
                Date = x.Date,
                CheckInTime = x.CheckInTime,
                CheckOutTime = x.CheckOutTime,
                WorkingHours = x.WorkingHours,
                LateMinutes = x.LateMinutes,
                OvertimeMinutes = x.OvertimeMinutes,
                Status = x.Status.ToString()
            })
            .ToList();

        return Result.Success(response);
    }
}