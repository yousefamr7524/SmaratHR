public class EmployeeAttendanceSummaryDto
{
    public int WorkingDays { get; set; }

    public int PresentDays { get; set; }

    public int AbsentDays { get; set; }

    public int LateDays { get; set; }

    public decimal TotalWorkingHours { get; set; }

    public decimal TotalOvertimeHours { get; set; }

    public decimal AttendanceRate { get; set; }

    public bool CheckedInToday { get; set; }

    public TimeOnly? TodayCheckIn { get; set; }

    public TimeOnly? TodayCheckOut { get; set; }
}