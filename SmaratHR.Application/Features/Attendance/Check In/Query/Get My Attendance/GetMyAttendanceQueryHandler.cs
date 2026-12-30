using MediatR;
using SmaratHR.API.Services;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Attendances.Errors;

namespace SmaratHR.Application.Features.Attendances.Queries.GetMyAttendance;

public class GetMyAttendanceQueryHandler
    : IRequestHandler<GetMyAttendanceQuery, Result<List<GetMyAttendanceResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetMyAttendanceQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<GetMyAttendanceResponse>>> Handle(
        GetMyAttendanceQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is null)
        {
            return Result.Failure<List<GetMyAttendanceResponse>>(
                AttendanceErrors.EmployeeNotFound);
        }

        var employee = await _unitOfWork.Employees
            .GetByApplicationUserIdAsync(
                _currentUserService.UserId,
                cancellationToken);

        if (employee is null)
        {
            return Result.Failure<List<GetMyAttendanceResponse>>(
                AttendanceErrors.EmployeeNotFound);
        }

        var attendances = await _unitOfWork.Attendances
            .GetEmployeeAttendancesAsync(
                employee.Id,
                cancellationToken);

        var response = attendances
            .Select(x => new GetMyAttendanceResponse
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