namespace SmaratHR.Application.Features.Reports.Payroll;

public class PayrollReportDto
{
    public string EmployeeCode { get; set; } = default!;

    public string EmployeeName { get; set; } = default!;

    public string Department { get; set; } = default!;

    public string Position { get; set; } = default!;

    public decimal BasicSalary { get; set; }

    public decimal HousingAllowance { get; set; }

    public decimal TransportationAllowance { get; set; }

    public decimal OtherAllowance { get; set; }

    public decimal OvertimeAmount { get; set; }

    public decimal LateDeduction { get; set; }

    public decimal LeaveDeduction { get; set; }

    public decimal InsuranceDeduction { get; set; }

    public decimal TaxDeduction { get; set; }

    public decimal GrossSalary { get; set; }

    public decimal NetSalary { get; set; }

    public string Status { get; set; } = default!;
}