public class DashboardChartsDto
{
    public List<ChartItemDto> EmployeesByDepartment { get; set; } = new();

    public List<ChartItemDto> AttendanceByWeek { get; set; } = new();

    public List<ChartItemDto> LeaveTypes { get; set; } = new();

    public List<ChartItemDto> PayrollStatus { get; set; } = new();
}