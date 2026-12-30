namespace SmaratHR.Application.Features.Departments.Errors;

using SmaratHR.Application.Common.Errors;

public static class DepartmentErrors
{
    public static readonly Error AlreadyExists =
        new(
            "Department.AlreadyExists",
            "Department name already exists.");

    public static readonly Error NotFound =
        new(
            "Department.NotFound",
            "Department was not found.");

    public static readonly Error HasEmployees =
        new(
            "Department.HasEmployees",
            "Department cannot be deleted because it has employees.");

    public static readonly Error Inactive =
        new(
            "Department.Inactive",
            "Department is inactive.");
    public static readonly Error NameRequired =
    new(
        "Department.NameRequired",
        "Department name is required.");
}