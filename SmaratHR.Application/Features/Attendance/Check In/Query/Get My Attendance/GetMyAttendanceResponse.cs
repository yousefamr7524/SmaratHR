namespace SmaratHR.Application.Features.Attendances.Queries.GetMyAttendance;

public class GetMyAttendanceResponse
{
    public DateOnly Date { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal WorkingHours { get; set; }

    public int LateMinutes { get; set; }

    public int OvertimeMinutes { get; set; }

    public string Status { get; set; } = string.Empty;
}