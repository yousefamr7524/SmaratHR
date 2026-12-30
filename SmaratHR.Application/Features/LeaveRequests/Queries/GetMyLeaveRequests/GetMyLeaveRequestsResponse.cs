using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetMyLeaveRequests;

public class GetMyLeaveRequestsResponse
{
    public int Id { get; set; }

    public string LeaveType { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int RequestedDays { get; set; }

    public int ChargeableDays { get; set; }

    public LeaveRequestStatus Status { get; set; }

    public string? Reason { get; set; }

    public string? AttachmentPath { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? RejectionReason { get; set; }
}