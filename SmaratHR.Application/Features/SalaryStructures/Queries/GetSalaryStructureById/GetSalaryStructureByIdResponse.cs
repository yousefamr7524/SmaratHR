namespace SmaratHR.Application.Features.SalaryStructures.Queries.GetSalaryStructureById;

public sealed record GetSalaryStructureByIdResponse
{
    public int Id { get; init; }

    public string Name { get; init; } = null!;

    public decimal BasicSalary { get; init; }

    public decimal HousingAllowance { get; init; }

    public decimal TransportationAllowance { get; init; }

    public decimal OtherAllowance { get; init; }

    public decimal InsuranceDeduction { get; init; }

    public decimal TaxDeduction { get; init; }
    public decimal OvertimeRatePerMinute { get; set; }

    public decimal LateDeductionPerMinute { get; set; }

    public decimal LeaveDeductionPerDay { get; set; }
    public bool IsActive { get; init; }
}