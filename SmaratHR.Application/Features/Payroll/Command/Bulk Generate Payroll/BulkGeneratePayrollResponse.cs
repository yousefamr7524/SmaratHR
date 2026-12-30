namespace SmaratHR.Application.Features.Payrolls.Commands.BulkGeneratePayroll;

public class BulkGeneratePayrollResponse
{
    public int Generated { get; set; }

    public int Skipped { get; set; }
}