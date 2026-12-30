using SmaratHR.Domain.Common;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Domain.Entities;

public class Payroll : BaseEntity
{
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    public int Year { get; set; }

    public int Month { get; set; }

    // Salary Snapshot
    public decimal BasicSalary { get; set; }

    public decimal HousingAllowance { get; set; }

    public decimal TransportationAllowance { get; set; }

    public decimal OtherAllowance { get; set; }

    // Attendance
    public decimal OvertimeAmount { get; set; }

    public decimal LateDeduction { get; set; }

    public decimal LeaveDeduction { get; set; }

    // Additional
    public decimal Bonus { get; set; }

    public decimal OtherDeduction { get; set; }

    // Government
    public decimal InsuranceDeduction { get; set; }

    public decimal TaxDeduction { get; set; }

    // Totals
    public decimal GrossSalary { get; set; }

    public decimal NetSalary { get; set; }

    public PayrollStatus Status { get; set; }

    public DateOnly PayrollDate { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime? PaidAt { get; set; }
}