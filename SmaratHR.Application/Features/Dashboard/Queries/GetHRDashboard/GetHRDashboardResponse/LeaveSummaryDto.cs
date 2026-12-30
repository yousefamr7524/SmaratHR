public class LeaveSummaryDto
{
    public int PendingRequests { get; set; }

    public int ApprovedRequests { get; set; }

    public int RejectedRequests { get; set; }

    public int CancelledRequests { get; set; }

    public int EmployeesOnLeaveToday { get; set; }
}