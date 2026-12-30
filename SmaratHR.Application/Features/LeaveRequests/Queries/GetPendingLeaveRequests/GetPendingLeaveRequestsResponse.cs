using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetPendingLeaveRequests;

public class GetPendingLeaveRequestsResponse
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public string EmployeeName { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string Position { get; set; } = null!;

    public string LeaveType { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int RequestedDays { get; set; }

    public int ChargeableDays { get; set; }

    public string? Reason { get; set; }

    public string? AttachmentPath { get; set; }

    public LeaveRequestStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
}