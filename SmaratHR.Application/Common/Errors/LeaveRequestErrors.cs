using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.LeaveRequests.Errors;

public static class LeaveRequestErrors
{
    public static readonly Error NotFound = new(
        "LeaveRequest.NotFound",
        "Leave request was not found.");

    public static readonly Error EmployeeNotFound = new(
        "LeaveRequest.EmployeeNotFound",
        "Employee was not found.");

    public static readonly Error LeaveTypeNotFound = new(
        "LeaveRequest.LeaveTypeNotFound",
        "Leave type was not found.");

    public static readonly Error LeaveTypeInactive = new(
        "LeaveRequest.LeaveTypeInactive",
        "Leave type is inactive.");

    public static readonly Error InvalidDateRange = new(
        "LeaveRequest.InvalidDateRange",
        "End date must be greater than or equal to start date.");

    public static readonly Error OverlappingLeave = new(
        "LeaveRequest.OverlappingLeave",
        "There is already a leave request during this period.");

    public static readonly Error InsufficientBalance = new(
        "LeaveRequest.InsufficientBalance",
        "Insufficient leave balance.");

    public static readonly Error AttachmentRequired = new(
        "LeaveRequest.AttachmentRequired",
        "Attachment is required for this leave type.");
    public static readonly Error InvalidStatus = new(
    "LeaveRequest.InvalidStatus",
    "Leave request has already been processed.");
    public static readonly Error Unauthorized = new(
    "LeaveRequest.Unauthorized",
    "You are not allowed to modify this leave request.");
}