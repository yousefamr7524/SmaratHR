namespace SmaratHR.Application.Features.EmployeeSalaries.Queries.GetEmployeeSalaryHistory;

public sealed record GetEmployeeSalaryHistoryResponse
{
    public int Id { get; init; }

    public int SalaryStructureId { get; init; }

    public string SalaryStructureName { get; init; } = null!;

    public decimal BasicSalary { get; init; }

    public decimal HousingAllowance { get; init; }

    public decimal TransportationAllowance { get; init; }

    public decimal OtherAllowance { get; init; }

    public decimal InsuranceDeduction { get; init; }

    public decimal TaxDeduction { get; init; }

    public DateOnly EffectiveFrom { get; init; }

    public DateOnly? EffectiveTo { get; init; }

    public bool IsActive { get; init; }
}