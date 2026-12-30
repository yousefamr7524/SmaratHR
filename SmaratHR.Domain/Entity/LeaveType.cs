using SmaratHR.Domain.Common;

public class LeaveType : BaseEntity
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DefaultDays { get; set; }

    public bool IsPaid { get; set; }

    public bool RequiresAttachment { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<LeaveBalance> LeaveBalances { get; set; }
        = new List<LeaveBalance>();

    public ICollection<LeaveRequest> LeaveRequests { get; set; }
        = new List<LeaveRequest>();
}