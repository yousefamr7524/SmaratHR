public class GetHRDashboardResponse
{
    public DashboardHeaderDto Header { get; set; } = new();

    public EmployeeSummaryDto Employees { get; set; } = new();

    public AttendanceSummaryDto Attendance { get; set; } = new();

    public LeaveSummaryDto Leaves { get; set; } = new();

    public PayrollSummaryDto Payroll { get; set; } = new();

    public DepartmentSummaryDto Departments { get; set; } = new();

    public SalarySummaryDto Salaries { get; set; } = new();

    public QuickStatisticsDto QuickStatistics { get; set; } = new();

    public DashboardChartsDto Charts { get; set; } = new();

    public List<RecentActivityDto> RecentActivities { get; set; } = new();


    public List<UpcomingEventDto> UpcomingEvents { get; set; } = new();

    public List<LateEmployeeDto> LateEmployees { get; set; } = new();

    public List<EmployeeOnLeaveDto> EmployeesOnLeave { get; set; } = new();

    public List<RecentEmployeeDto> NewEmployees { get; set; } = new();
}