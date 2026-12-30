public class EmployeePayrollSummaryDto
{
    public decimal NetSalary { get; set; }

    public decimal GrossSalary { get; set; }

    public decimal OvertimeAmount { get; set; }

    public decimal LeaveDeduction { get; set; }

    public decimal LateDeduction { get; set; }

    public decimal InsuranceDeduction { get; set; }

    public decimal TaxDeduction { get; set; }

    public string PayrollStatus { get; set; } = string.Empty;

    public DateOnly PayrollDate { get; set; }
}