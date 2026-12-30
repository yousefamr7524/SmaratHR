using MediatR;
using SmaratHR.Application.Common.Errors;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;

namespace SmaratHR.Application.Features.Reports.Payroll.ExportPayrollExcel;

public class ExportPayrollExcelHandler
    : IRequestHandler<ExportPayrollExcelQuery, Result<byte[]>>
{
    private readonly IPayrollRepository _payrollRepository;

    private readonly IExcelService _excelService;

    public ExportPayrollExcelHandler(
        IPayrollRepository payrollRepository,
        IExcelService excelService)
    {
        _payrollRepository = payrollRepository;
        _excelService = excelService;
    }

    public async Task<Result<byte[]>> Handle(
        ExportPayrollExcelQuery request,
        CancellationToken cancellationToken)
    {
        var payrolls =
            await _payrollRepository.GetPayrollReportAsync(
                request.EmployeeId,
                request.Month,
                request.Year,
                cancellationToken);

        if (!payrolls.Any())
        {
            return Result.Failure<byte[]>(
    PayrollErrors.NotFound);
        }

        var excel =
            _excelService.GeneratePayrollReport(
                payrolls,
                request.SheetName);

        return Result.Success(excel);
    }
}