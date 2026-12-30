using SmaratHR.Domain.Common;

namespace SmaratHR.Domain.Entities;

public class SalaryStructure : BaseEntity
{
    public string Name { get; set; } = null!;
    public decimal BasicSalary { get; set; }

    public decimal HousingAllowance { get; set; }

    public decimal TransportationAllowance { get; set; }

    public decimal OtherAllowance { get; set; }

    public decimal InsuranceDeduction { get; set; }

    public decimal TaxDeduction { get; set; }

    public decimal OvertimeRatePerMinute { get; set; }

    public decimal LateDeductionPerMinute { get; set; }

    public decimal LeaveDeductionPerDay { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<EmployeeSalary> EmployeeSalaries { get; set; }
        = new List<EmployeeSalary>();
}