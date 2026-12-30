using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.SalaryStructures.Errors;

public static class SalaryStructureErrors
{
    public static readonly Error AlreadyExists =
        new(
            "SalaryStructure.AlreadyExists",
            "Salary structure already exists.");

    public static readonly Error NotFound =
        new(
            "SalaryStructure.NotFound",
            "Salary structure was not found.");
    public static readonly Error CannotDelete =
    new(
        "SalaryStructure.CannotDelete",
        "Salary structure is assigned to one or more employees.");
}