using SmaratHR.Application.Common.Errors;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveBalances.Errors;

public static class LeaveBalanceErrors
{
    public static readonly Error EmployeeNotFound = new(
        "LeaveBalance.EmployeeNotFound",
        "Employee not found.");

    public static readonly Error AlreadyInitialized = new(
        "LeaveBalance.AlreadyInitialized",
        "Leave balances already initialized.");

    public static readonly Error LeaveTypesNotFound = new(
        "LeaveBalance.LeaveTypesNotFound",
        "No active leave types found.");
    public static readonly Error NotFound =
    new(
        "LeaveBalance.NotFound",
        "Leave balance was not found.");
    public static readonly Error InsufficientBalance =
       new(
           "LeaveBalance.InsufficientBalance",
           "Insufficient leave balance.");
   
}
