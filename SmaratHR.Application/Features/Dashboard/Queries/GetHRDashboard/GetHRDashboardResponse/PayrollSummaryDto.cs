public class PayrollSummaryDto
{
    public int DraftPayrolls { get; set; }

    public int ApprovedPayrolls { get; set; }

    public int PaidPayrolls { get; set; }

    public decimal MonthlyPayrollCost { get; set; }

    public decimal AverageSalary { get; set; }

    public decimal HighestSalary { get; set; }

    public decimal LowestSalary { get; set; }

    public decimal TotalOvertime { get; set; }

    public decimal TotalLateDeduction { get; set; }

    public decimal TotalLeaveDeduction { get; set; }
}