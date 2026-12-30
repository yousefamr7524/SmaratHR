namespace SmaratHR.Application.Features.Payrolls.Queries.GetPayrollById;

public class GetPayrollByIdResponse
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = default!;

    public string EmployeeName { get; set; } = default!;

    public int Year { get; set; }

    public int Month { get; set; }

    public decimal BasicSalary { get; set; }

    public decimal HousingAllowance { get; set; }

    public decimal TransportationAllowance { get; set; }

    public decimal OtherAllowance { get; set; }

    public decimal OvertimeAmount { get; set; }

    public decimal LateDeduction { get; set; }

    public decimal LeaveDeduction { get; set; }

    public decimal Bonus { get; set; }

    public decimal OtherDeduction { get; set; }

    public decimal InsuranceDeduction { get; set; }

    public decimal TaxDeduction { get; set; }

    public decimal GrossSalary { get; set; }

    public decimal NetSalary { get; set; }

    public string Status { get; set; } = default!;

    public DateOnly PayrollDate { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime? PaidAt { get; set; }
}