using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.Employees.Errors;

public static class EmployeeErrors
{
    public static readonly Error NotFound =
        new(
            "Employee.NotFound",
            "Employee was not found.");

    public static readonly Error EmployeeCodeAlreadyExists =
        new(
            "Employee.EmployeeCodeAlreadyExists",
            "Employee code already exists.");

    public static readonly Error EmailAlreadyExists =
        new(
            "Employee.EmailAlreadyExists",
            "Email already exists.");

    public static readonly Error DepartmentNotFound =
        new(
            "Employee.DepartmentNotFound",
            "Department was not found.");

    public static readonly Error PositionNotFound =
        new(
            "Employee.PositionNotFound",
            "Position was not found.");

    public static readonly Error InvalidDepartmentPosition =
        new(
            "Employee.InvalidDepartmentPosition",
            "The selected position does not belong to the selected department.");

    public static readonly Error ManagerNotFound =
        new(
            "Employee.ManagerNotFound",
            "Manager was not found.");
}