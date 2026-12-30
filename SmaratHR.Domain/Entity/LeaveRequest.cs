using SmaratHR.Domain.Common;
using SmaratHR.Domain.Entities;

public class LeaveRequest : BaseEntity
{
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    public int LeaveTypeId { get; set; }

    public LeaveType LeaveType { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int RequestedDays { get; set; }

    public int ChargeableDays { get; set; }

    public string Reason { get; set; } = null!;

    public string? AttachmentPath { get; set; }

    public LeaveRequestStatus Status { get; set; }

    public int? ApprovedByEmployeeId { get; set; }

    public Employee? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? RejectionReason { get; set; }
}