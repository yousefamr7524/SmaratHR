namespace SmaratHR.Application.Features.EmployeeSalaries.Queries.GetCurrentEmployeeSalary;

public sealed record GetCurrentEmployeeSalaryResponse
{
    public int EmployeeId { get; init; }

    public string EmployeeName { get; init; } = null!;

    public int SalaryStructureId { get; init; }

    public string SalaryStructureName { get; init; } = null!;

    public decimal BasicSalary { get; init; }

    public decimal HousingAllowance { get; init; }

    public decimal TransportationAllowance { get; init; }

    public decimal OtherAllowance { get; init; }

    public decimal InsuranceDeduction { get; init; }

    public decimal TaxDeduction { get; init; }

    public DateOnly EffectiveFrom { get; init; }
}