namespace SmaratHR.Application.Features.Attendances.Queries.GetEmployeeAttendance;

public class GetEmployeeAttendanceResponse
{
    public DateOnly Date { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal WorkingHours { get; set; }

    public int LateMinutes { get; set; }

    public int OvertimeMinutes { get; set; }

    public string Status { get; set; } = string.Empty;
}