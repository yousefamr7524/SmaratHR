using SmaratHR.Application.Features.Reports.Payroll;

namespace SmaratHR.Application.Common.Interfaces;

public interface IPdfService
{
    byte[] GeneratePayrollReport(
        List<PayrollReportDto> payrolls,
        string title);
}