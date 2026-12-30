using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Reports.Payroll.ExportPayrollPdf;

public class ExportPayrollPdfQuery : IRequest<Result<byte[]>>
{
    public int? EmployeeId { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public string Title =>
        EmployeeId.HasValue
            ? $"Payroll Report - Employee #{EmployeeId}"
            : $"Payroll Report - {Month}/{Year}";
}