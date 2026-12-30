public class AttendanceSummaryDto
{
    public int PresentToday { get; set; }

    public int AbsentToday { get; set; }

    public int LateToday { get; set; }

    public int CheckedInToday { get; set; }

    public int NotCheckedInToday { get; set; }

    public decimal AverageWorkingHours { get; set; }

    public decimal AttendanceRate { get; set; }
}