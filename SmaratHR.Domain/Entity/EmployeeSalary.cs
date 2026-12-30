using SmaratHR.Domain.Common;

namespace SmaratHR.Domain.Entities;

public class EmployeeSalary : BaseEntity
{
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    public int SalaryStructureId { get; set; }

    public SalaryStructure SalaryStructure { get; set; } = null!;

    public decimal BasicSalary { get; set; }

    public decimal HousingAllowance { get; set; }

    public decimal TransportationAllowance { get; set; }

    public decimal OtherAllowance { get; set; }

    public decimal InsuranceDeduction { get; set; }

    public decimal TaxDeduction { get; set; }

    public bool IsActive { get; set; } = true;

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }
}