namespace SmaratHR.Application.Features.Payrolls.Commands.BulkApprovePayroll;

public class BulkApprovePayrollResponse
{
    public int Approved { get; set; }

    public int Skipped { get; set; }
}