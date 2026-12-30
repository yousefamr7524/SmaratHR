namespace SmaratHR.Infrastructure.Identity;

public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string HR = "HR";
    public const string Employee = "Employee";

    public static readonly string[] AllRoles =
    {
        SuperAdmin,
        HR,
        Employee
    };
}