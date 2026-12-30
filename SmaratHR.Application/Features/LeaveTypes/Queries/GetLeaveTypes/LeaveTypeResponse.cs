namespace SmaratHR.Application.Features.LeaveTypes.Queries.GetLeaveTypes;

public class LeaveTypeResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DefaultDays { get; set; }

    public bool IsPaid { get; set; }

    public bool RequiresAttachment { get; set; }

    public bool IsActive { get; set; }
}