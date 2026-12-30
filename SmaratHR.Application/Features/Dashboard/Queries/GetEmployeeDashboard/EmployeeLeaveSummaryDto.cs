public class EmployeeLeaveSummaryDto
{
    public int TotalBalance { get; set; }

    public int UsedDays { get; set; }

    public int RemainingDays { get; set; }

    public int PendingRequests { get; set; }

    public int ApprovedRequests { get; set; }

    public List<EmployeeLeaveRequestDto> RecentRequests { get; set; } = new();
}