using SmaratHR.Application.Features.Reports.Payroll;

namespace SmaratHR.Application.Common.Interfaces;

public interface IExcelService
{
    byte[] GeneratePayrollReport(
        List<PayrollReportDto> payrolls,
        string sheetName);
}