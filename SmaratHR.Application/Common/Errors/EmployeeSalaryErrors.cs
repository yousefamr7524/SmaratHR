using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.EmployeeSalaries.Errors;

public static class EmployeeSalaryErrors
{
    public static readonly Error EmployeeNotFound =
        new(
            "EmployeeSalary.EmployeeNotFound",
            "Employee was not found.");

    public static readonly Error SalaryStructureNotFound =
        new(
            "EmployeeSalary.SalaryStructureNotFound",
            "Salary structure was not found.");

    public static readonly Error ActiveSalaryAlreadyExists =
        new(
            "EmployeeSalary.ActiveSalaryAlreadyExists",
            "Employee already has an active salary.");
    public static readonly Error CurrentSalaryNotFound =
    new(
        "EmployeeSalary.CurrentSalaryNotFound",
        "Employee has no active salary.");
}