namespace SmaratHR.Application.Features.Payrolls.Queries.GetEmployeePayrollHistory;

public class GetEmployeePayrollHistoryResponse
{
    public int PayrollId { get; set; }

    public int Year { get; set; }

    public int Month { get; set; }

    public decimal GrossSalary { get; set; }

    public decimal NetSalary { get; set; }

    public string Status { get; set; } = default!;

    public DateOnly PayrollDate { get; set; }

    public DateTime? PaidAt { get; set; }
}