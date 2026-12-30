using MediatR;
using Microsoft.AspNetCore.Http;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Dashboard.Errors;
using SmaratHR.Domain.Enums;
using System.Security.Claims;

namespace SmaratHR.Application.Features.Dashboard.Queries.GetEmployeeDashboard;

public class GetEmployeeDashboardHandler
    : IRequestHandler<GetEmployeeDashboardQuery,
        Result<GetEmployeeDashboardResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetEmployeeDashboardHandler(
        IUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Result<GetEmployeeDashboardResponse>> Handle(
        GetEmployeeDashboardQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _httpContextAccessor.HttpContext?
            .User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result.Failure<GetEmployeeDashboardResponse>(
                DashboardErrors.UserNotFound);
        }

        var employee =
            await _unitOfWork.Employees
                .GetByApplicationUserIdAsync(
                    userId,
                    cancellationToken);

        if (employee is null)
        {
            return Result.Failure<GetEmployeeDashboardResponse>(
                DashboardErrors.EmployeeNotFound);
        }

        employee =
            await _unitOfWork.Employees
                .GetEmployeeDashboardAsync(
                    employee.Id,
                    cancellationToken);

        var response = new GetEmployeeDashboardResponse();

        #region Header

        response.Header = new EmployeeHeaderDto
        {
            FullName =
                employee!.FirstName,

            EmployeeCode =
                employee.EmployeeCode,

            Department =
                employee.Department?.Name ?? "-",

            Position =
                employee.Position?.Name ?? "-",

            CurrentDate =
                DateTime.UtcNow,

            Greeting =
                DateTime.Now.Hour < 12
                    ? "Good Morning"
                    : DateTime.Now.Hour < 18
                        ? "Good Afternoon"
                        : "Good Evening"
        };

        #endregion

        #region Profile

        response.Profile = new EmployeeProfileDto
        {
            EmployeeId =
                employee.Id,

            FullName =
                employee.FirstName,

            EmployeeCode =
                employee.EmployeeCode,

            Email =
                employee.Email,

            PhoneNumber =
                employee.MobileNumber,

            Department =
                employee.Department?.Name ?? "-",

            Position =
                employee.Position?.Name ?? "-",

            JoiningDate =
                DateOnly.FromDateTime(employee.JoiningDate),

            EmploymentStatus =
                employee.Status.ToString(),

            ProfileImage =
                employee.ProfilePhoto
        };

        #endregion

        #region Attendance

        var monthlyAttendance =
            await _unitOfWork.Attendances
                .GetMonthlyAttendanceAsync(
                    employee.Id,
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    cancellationToken);

        var todayAttendance =
            await _unitOfWork.Attendances
                .GetTodayAttendanceAsync(
                    employee.Id,
                    cancellationToken);

        int presentDays =
            monthlyAttendance.Count(x => x.Status == AttendanceStatus.Present);

        int absentDays =
            monthlyAttendance.Count(x => x.Status == AttendanceStatus.Absent);

        int lateDays =
            monthlyAttendance.Count(x => x.LateMinutes > 0);

        decimal totalWorkingHours =
            monthlyAttendance.Sum(x => x.WorkingHours);

        decimal overtimeHours =
            monthlyAttendance.Sum(x => x.OvertimeMinutes) / 60m;

        int workingDays =
            monthlyAttendance.Count;

        decimal attendanceRate =
            workingDays == 0
                ? 0
                : Math.Round(
                    (decimal)presentDays / workingDays * 100,
                    2);

        response.Attendance =
            new EmployeeAttendanceSummaryDto
            {
                WorkingDays = workingDays,

                PresentDays = presentDays,

                AbsentDays = absentDays,

                LateDays = lateDays,

                TotalWorkingHours =
                    totalWorkingHours,

                TotalOvertimeHours =
                    overtimeHours,

                AttendanceRate =
                    attendanceRate,

                CheckedInToday =
                    todayAttendance is not null,

                TodayCheckIn =
                    todayAttendance?.CheckInTime.HasValue == true
                        ? TimeOnly.FromDateTime(todayAttendance.CheckInTime.Value)
                        : (TimeOnly?)null,

                TodayCheckOut =
                    todayAttendance?.CheckOutTime.HasValue == true
                        ? TimeOnly.FromDateTime(todayAttendance.CheckOutTime.Value)
                        : (TimeOnly?)null
            };

        #endregion

        #region Payroll

        var payroll =
            await _unitOfWork.Payrolls
                .GetLatestPayrollAsync(
                    employee.Id,
                    cancellationToken);

        if (payroll is not null)
        {
            response.Payroll =
                new EmployeePayrollSummaryDto
                {
                    GrossSalary =
                        payroll.GrossSalary,

                    NetSalary =
                        payroll.NetSalary,

                    OvertimeAmount =
                        payroll.OvertimeAmount,

                    LeaveDeduction =
                        payroll.LeaveDeduction,

                    LateDeduction =
                        payroll.LateDeduction,

                    InsuranceDeduction =
                        payroll.InsuranceDeduction,

                    TaxDeduction =
                        payroll.TaxDeduction,

                    PayrollStatus =
                        payroll.Status.ToString(),

                    PayrollDate =
                        payroll.PayrollDate
                };
        }

        #endregion
        #region Leaves

        var leaveBalances =
            await _unitOfWork.LeaveBalances
                .GetEmployeeBalancesAsync(
                    employee.Id,
                    cancellationToken);

        var leaveRequests =
            await _unitOfWork.LeaveRequests
                .GetEmployeeRequestsAsync(
                    employee.Id,
                    cancellationToken);

        response.Leaves = new EmployeeLeaveSummaryDto
        {
            TotalBalance =
                leaveBalances.Sum(x => x.TotalDays),

            UsedDays =
                leaveBalances.Sum(x => x.UsedDays),

            RemainingDays =
                leaveBalances.Sum(x => x.RemainingDays),

            PendingRequests =
                leaveRequests.Count(x =>
                    x.Status == LeaveRequestStatus.Pending),

            ApprovedRequests =
                leaveRequests.Count(x =>
                    x.Status == LeaveRequestStatus.Approved),

            RecentRequests =
                leaveRequests
                    .OrderByDescending(x => x.CreateAt)
                    .Take(5)
                    .Select(x => new EmployeeLeaveRequestDto
                    {
                        Id = x.Id,

                        LeaveType =
                            x.LeaveType.Name,

                        StartDate =
                            x.StartDate,

                        EndDate =
                            x.EndDate,

                        Days =
                            x.ChargeableDays,

                        Status =
                            x.Status.ToString()
                    })
                    .ToList()
        };

        #endregion

        #region Shift

        if (employee.WorkShift is not null)
        {
            response.Shift =
                new EmployeeShiftDto
                {
                    ShiftName =
                        employee.WorkShift.Name,

                    StartTime =
                        employee.WorkShift.StartTime,

                    EndTime =
                        employee.WorkShift.EndTime,

                    GracePeriodMinutes =
                        employee.WorkShift.GracePeriodMinutes
                };
        }

        #endregion

        #region Quick Statistics

        response.QuickStatistics =
            new EmployeeQuickStatisticsDto
            {
                AttendanceRate =
                    response.Attendance.AttendanceRate,

                OvertimeHours =
                    response.Attendance.TotalOvertimeHours,

                RemainingLeaveDays =
                    response.Leaves.RemainingDays,

                CurrentMonthSalary =
                    response.Payroll.NetSalary
            };

        #endregion

        return Result.Success(response);
    }
}