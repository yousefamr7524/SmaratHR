public class EmployeeShiftDto
{
    public string ShiftName { get; set; } = string.Empty;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int GracePeriodMinutes { get; set; }
}