using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Dashboard.Queries.GetHRDashboard;

public class GetHRDashboardHandler
    : IRequestHandler<GetHRDashboardQuery, Result<GetHRDashboardResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetHRDashboardHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetHRDashboardResponse>> Handle(
        GetHRDashboardQuery request,
        CancellationToken cancellationToken)
    {
        var response = new GetHRDashboardResponse();

        response.Header = new DashboardHeaderDto
        {
            CompanyName = "Smarat HR",

            CurrentUser = "HR",

            CurrentDate = DateTime.UtcNow,

            Greeting =
                DateTime.Now.Hour < 12
                    ? "Good Morning"
                    : DateTime.Now.Hour < 18
                        ? "Good Afternoon"
                        : "Good Evening"
        };

        #region Employees

        response.Employees = new EmployeeSummaryDto
        {
            TotalEmployees =
                await _unitOfWork.Employees
                    .GetTotalEmployeesAsync(cancellationToken),

            ActiveEmployees =
                await _unitOfWork.Employees
                    .GetActiveEmployeesCountAsync(cancellationToken),

            InactiveEmployees =
                await _unitOfWork.Employees
                    .GetInactiveEmployeesCountAsync(cancellationToken),

            Managers =
                await _unitOfWork.Employees
                    .GetManagersCountAsync(cancellationToken),

            MaleEmployees =
                await _unitOfWork.Employees
                    .GetMaleEmployeesCountAsync(cancellationToken),

            FemaleEmployees =
                await _unitOfWork.Employees
                    .GetFemaleEmployeesCountAsync(cancellationToken),

            NewEmployeesThisMonth =
                await _unitOfWork.Employees
                    .GetNewEmployeesThisMonthCountAsync(cancellationToken),

            TotalDepartments =
                await _unitOfWork.Departments
                    .GetTotalDepartmentsAsync(cancellationToken),

            TotalPositions =
                await _unitOfWork.Positions
                    .GetTotalPositionsAsync(cancellationToken),

            TotalWorkShifts =
                await _unitOfWork.WorkShifts
                    .GetTotalWorkShiftsAsync(cancellationToken)
        };

        #endregion

        #region Attendance

        response.Attendance = new AttendanceSummaryDto
        {
            PresentToday =
                await _unitOfWork.Attendances
                    .GetPresentTodayAsync(cancellationToken),

            AbsentToday =
                await _unitOfWork.Attendances
                    .GetAbsentTodayAsync(cancellationToken),

            LateToday =
                await _unitOfWork.Attendances
                    .GetLateTodayAsync(cancellationToken),

            AverageWorkingHours =
                await _unitOfWork.Attendances
                    .GetAverageWorkingHoursTodayAsync(cancellationToken)
        };

        #endregion

        #region Leaves

        response.Leaves = new LeaveSummaryDto
        {
            PendingRequests =
                await _unitOfWork.LeaveRequests
                    .GetPendingCountAsync(cancellationToken),

            ApprovedRequests =
                await _unitOfWork.LeaveRequests
                    .GetApprovedCountAsync(cancellationToken),

            RejectedRequests =
                await _unitOfWork.LeaveRequests
                    .GetRejectedCountAsync(cancellationToken),

            CancelledRequests =
                await _unitOfWork.LeaveRequests
                    .GetCancelledCountAsync(cancellationToken),

            EmployeesOnLeaveToday =
                await _unitOfWork.LeaveRequests
                    .GetEmployeesOnLeaveTodayAsync(cancellationToken)
        };

        #endregion
        #region Payroll

        response.Payroll = new PayrollSummaryDto
        {
            DraftPayrolls =
                await _unitOfWork.Payrolls
                    .GetDraftPayrollsAsync(cancellationToken),

            ApprovedPayrolls =
                await _unitOfWork.Payrolls
                    .GetApprovedPayrollsAsync(cancellationToken),

            PaidPayrolls =
                await _unitOfWork.Payrolls
                    .GetPaidPayrollsAsync(cancellationToken),

            MonthlyPayrollCost =
                await _unitOfWork.Payrolls
                    .GetMonthlyPayrollCostAsync(cancellationToken),

            AverageSalary =
                await _unitOfWork.EmployeeSalaries
                    .GetAverageSalaryAsync(cancellationToken),

            HighestSalary =
                await _unitOfWork.EmployeeSalaries
                    .GetHighestSalaryAsync(cancellationToken),

            LowestSalary =
                await _unitOfWork.EmployeeSalaries
                    .GetLowestSalaryAsync(cancellationToken)
        };

        #endregion

        #region Departments

        var largestDepartment =
            await _unitOfWork.Departments
                .GetLargestDepartmentAsync(cancellationToken);

        var smallestDepartment =
            await _unitOfWork.Departments
                .GetSmallestDepartmentAsync(cancellationToken);

        response.Departments = new DepartmentSummaryDto
        {
            TotalDepartments =
                await _unitOfWork.Departments
                    .GetTotalDepartmentsAsync(cancellationToken),

            LargestDepartment =
                largestDepartment?.Name,

            LargestDepartmentEmployees =
                largestDepartment?.employees.Count ?? 0,

            SmallestDepartment =
                smallestDepartment?.Name,

            SmallestDepartmentEmployees =
                smallestDepartment?.employees.Count ?? 0
        };

        #endregion

        #region Salaries

        var totalInsurance =
            await _unitOfWork.EmployeeSalaries
                .GetTotalInsuranceAsync(cancellationToken);

        var totalTax =
            await _unitOfWork.EmployeeSalaries
                .GetTotalTaxAsync(cancellationToken);

        response.Salaries = new SalarySummaryDto
        {
            TotalInsurance = totalInsurance,

            TotalTax = totalTax,

            TotalGrossSalary =
                response.Payroll.MonthlyPayrollCost,

            TotalNetSalary =
                response.Payroll.MonthlyPayrollCost
                - totalInsurance
                - totalTax
        };

        #endregion

        #region Quick Statistics

        response.QuickStatistics = new QuickStatisticsDto
        {
            AttendanceRate =
                response.Attendance.AttendanceRate,

            AverageWorkingHours =
                response.Attendance.AverageWorkingHours,

            MonthlyPayrollCost =
                response.Payroll.MonthlyPayrollCost,

            AverageSalary =
                response.Payroll.AverageSalary,

            PendingLeaveRequests =
                response.Leaves.PendingRequests,

            EmployeesOnLeaveToday =
                response.Leaves.EmployeesOnLeaveToday
        };

        #endregion
        #region New Employees

        var newEmployees =
            await _unitOfWork.Employees
                .GetRecentlyJoinedEmployeesAsync(
                    5,
                    cancellationToken);

        response.NewEmployees =
            newEmployees
                .Select(x => new RecentEmployeeDto
                {
                    EmployeeId = x.Id,

                    EmployeeCode = x.EmployeeCode,

                    FullName =
                        $"{x.FirstName} {x.LastName}",

                    Department =
                        x.Department.Name,

                    JoiningDate =
                        DateOnly.FromDateTime(x.JoiningDate)
                })
                .ToList();

        #endregion

        #region Late Employees

        var lateAttendances =
            await _unitOfWork.Attendances
                .GetLateAttendancesTodayAsync(
                    cancellationToken);

        response.LateEmployees =
            lateAttendances
                .Select(x => new LateEmployeeDto
                {
                    EmployeeId = x.EmployeeId,

                    EmployeeCode =
                        x.Employee.EmployeeCode,

                    FullName =
                        $"{x.Employee.FirstName} {x.Employee.LastName}",

                    Department =
                        x.Employee.Department.Name,

                    LateMinutes =
                        x.LateMinutes
                })
                .ToList();

        #endregion

        #region Employees On Leave

        var employeesOnLeave =
            await _unitOfWork.LeaveRequests
                .GetEmployeesOnLeaveTodayDetailsAsync(
                    cancellationToken);

        response.EmployeesOnLeave =
            employeesOnLeave
                .Select(x => new EmployeeOnLeaveDto
                {
                    EmployeeId = x.EmployeeId,

                    EmployeeCode =
                        x.Employee.EmployeeCode,

                    FullName =
                        $"{x.Employee.FirstName} {x.Employee.LastName}",

                    LeaveType =
                        x.LeaveType.Name,

                    EndDate =
                        x.EndDate
                })
                .ToList();

        #endregion

        #region Charts

        response.Charts = new DashboardChartsDto
        {
            EmployeesByDepartment = new(),

            AttendanceByWeek = new(),

            LeaveTypes = new(),

            PayrollStatus = new()
            {
                new ChartItemDto
                {
                    Label = "Draft",
                    Value = response.Payroll.DraftPayrolls
                },

                new ChartItemDto
                {
                    Label = "Approved",
                    Value = response.Payroll.ApprovedPayrolls
                },

                new ChartItemDto
                {
                    Label = "Paid",
                    Value = response.Payroll.PaidPayrolls
                }
            }
        };

        #endregion

        #region Recent Activities

        response.RecentActivities = new();

        #endregion

        #region Upcoming Events

        response.UpcomingEvents = new();

        #endregion

        return Result.Success(response);
    }
}