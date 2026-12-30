public class EmployeeLeaveRequestDto
{
    public int Id { get; set; }

    public string LeaveType { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int Days { get; set; }

    public string Status { get; set; } = string.Empty;
}