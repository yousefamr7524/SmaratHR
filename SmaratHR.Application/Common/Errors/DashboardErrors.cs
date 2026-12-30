using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.Dashboard.Errors;

public static class DashboardErrors
{
    public static readonly Error UserNotFound =
        new(
            "Dashboard.UserNotFound",
            "Current user was not found.");

    public static readonly Error EmployeeNotFound =
        new(
            "Dashboard.EmployeeNotFound",
            "Employee was not found.");

    public static readonly Error EmployeeSalaryNotFound =
        new(
            "Dashboard.EmployeeSalaryNotFound",
            "Employee salary was not found.");

    public static readonly Error PayrollNotFound =
        new(
            "Dashboard.PayrollNotFound",
            "Payroll was not found.");

    public static readonly Error AttendanceNotFound =
        new(
            "Dashboard.AttendanceNotFound",
            "Attendance record was not found.");

    public static readonly Error LeaveBalanceNotFound =
        new(
            "Dashboard.LeaveBalanceNotFound",
            "Leave balance was not found.");

    public static readonly Error ShiftNotFound =
        new(
            "Dashboard.ShiftNotFound",
            "Employee shift was not found.");

    public static readonly Error DashboardDataNotFound =
        new(
            "Dashboard.DataNotFound",
            "Dashboard data was not found.");
}