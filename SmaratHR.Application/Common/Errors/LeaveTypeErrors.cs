using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.LeaveTypes.Errors;

public static class LeaveTypeErrors
{
    public static readonly Error NotFound =
        new(
            "LeaveType.NotFound",
            "Leave type was not found.");

    public static readonly Error NameAlreadyExists =
        new(
            "LeaveType.NameAlreadyExists",
            "Leave type name already exists.");

    public static readonly Error CannotDelete =
        new(
            "LeaveType.CannotDelete",
            "Leave type cannot be deleted because it is already in use.");
}