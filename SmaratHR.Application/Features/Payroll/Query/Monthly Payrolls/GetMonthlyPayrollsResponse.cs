namespace SmaratHR.Application.Features.Payrolls.Queries.GetMonthlyPayrolls;

public class GetMonthlyPayrollsResponse
{
    public int PayrollId { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = default!;

    public string EmployeeName { get; set; } = default!;

    public decimal GrossSalary { get; set; }

    public decimal NetSalary { get; set; }

    public string Status { get; set; } = default!;

    public DateOnly PayrollDate { get; set; }
}