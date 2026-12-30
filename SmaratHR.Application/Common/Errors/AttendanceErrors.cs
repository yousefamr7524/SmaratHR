using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.Attendances.Errors;

public static class AttendanceErrors
{
    public static readonly Error EmployeeNotFound =
        new(
            "Attendance.EmployeeNotFound",
            "Employee was not found.");

    public static readonly Error AlreadyCheckedIn =
        new(
            "Attendance.AlreadyCheckedIn",
            "Employee has already checked in today.");

    public static readonly Error AttendanceNotFound =
        new(
            "Attendance.NotFound",
            "Attendance record was not found.");

    public static readonly Error AlreadyCheckedOut =
        new(
            "Attendance.AlreadyCheckedOut",
            "Employee has already checked out.");
    public static readonly Error InvalidCheckOutTime =
    new(
        "Attendance.InvalidCheckOutTime",
        "Check out time must be greater than check in time.");
    public static readonly Error WorkShiftNotAssigned =
    new(
        "Attendance.WorkShiftNotAssigned",
        "Employee does not have an active work shift.");
}