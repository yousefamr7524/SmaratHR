namespace SmaratHR.Application.Features.LeaveBalances.Queries.GetEmployeeLeaveBalances;

public sealed class EmployeeLeaveBalanceResponse
{
    public int LeaveTypeId { get; set; }

    public string LeaveType { get; set; } = null!;

    public int TotalDays { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }
}