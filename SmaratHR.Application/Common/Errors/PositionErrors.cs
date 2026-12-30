using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.Positions.Errors;

public static class PositionErrors
{
    public static readonly Error NotFound =
        new(
            "Position.NotFound",
            "Position was not found.");

    public static readonly Error AlreadyExists =
        new(
            "Position.AlreadyExists",
            "Position already exists.");

    public static readonly Error InUse =
        new(
            "Position.InUse",
            "Position cannot be deleted because it has employees.");

    public static readonly Error InvalidDepartment =
        new(
            "Position.InvalidDepartment",
            "Department was not found.");

    public static readonly Error Inactive =
        new(
            "Position.Inactive",
            "Position is inactive.");
}