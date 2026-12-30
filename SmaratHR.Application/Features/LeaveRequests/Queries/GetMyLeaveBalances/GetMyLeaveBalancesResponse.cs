namespace SmaratHR.Application.Features.LeaveBalances.Queries.GetMyLeaveBalances;

public class GetMyLeaveBalancesResponse
{
    public int LeaveTypeId { get; set; }

    public string LeaveType { get; set; } = null!;

    public int TotalDays { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }

    public bool IsPaid { get; set; }
}