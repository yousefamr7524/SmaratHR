public class EmployeeOnLeaveDto
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string LeaveType { get; set; } = string.Empty;

    public DateOnly EndDate { get; set; }
}