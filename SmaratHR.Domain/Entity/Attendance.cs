using SmaratHR.Domain.Common;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Domain.Entities;

public class Attendance : BaseEntity
{
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    public DateOnly Date { get; set; }

    public DateTime? CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal WorkingHours { get; set; }

    public int LateMinutes { get; set; }

    public int OvertimeMinutes { get; set; }

    public AttendanceStatus Status { get; set; }

    public string? Notes { get; set; }
}