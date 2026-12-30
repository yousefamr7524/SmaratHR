using MediatR;
using SmaratHR.Application.Common.Errors;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;

namespace SmaratHR.Application.Features.Reports.Payroll.ExportPayrollPdf;

public class ExportPayrollPdfHandler
    : IRequestHandler<ExportPayrollPdfQuery, Result<byte[]>>
{
    private readonly IPayrollRepository _payrollRepository;

    private readonly IPdfService _pdfService;

    public ExportPayrollPdfHandler(
        IPayrollRepository payrollRepository,
        IPdfService pdfService)
    {
        _payrollRepository = payrollRepository;
        _pdfService = pdfService;
    }

    public async Task<Result<byte[]>> Handle(
        ExportPayrollPdfQuery request,
        CancellationToken cancellationToken)
    {
        var payrolls =
            await _payrollRepository.GetPayrollReportAsync(
                request.EmployeeId,
                request.Month,
                request.Year,
                cancellationToken);

        if (payrolls.Count == 0)
        {
            return Result.Failure<byte[]>(
     PayrollErrors.NotFound);
        }

        var pdf =
            _pdfService.GeneratePayrollReport(
                payrolls,
                request.Title);

        return Result.Success(pdf);
    }
}