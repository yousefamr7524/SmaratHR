public class GetEmployeeDashboardResponse
{
    public EmployeeHeaderDto Header { get; set; } = new();

    public EmployeeProfileDto Profile { get; set; } = new();

    public EmployeeAttendanceSummaryDto Attendance { get; set; } = new();

    public EmployeePayrollSummaryDto Payroll { get; set; } = new();

    public EmployeeLeaveSummaryDto Leaves { get; set; } = new();

    public EmployeeShiftDto Shift { get; set; } = new();

    public EmployeeQuickStatisticsDto QuickStatistics { get; set; } = new();
}