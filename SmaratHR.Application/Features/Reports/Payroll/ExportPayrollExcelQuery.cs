using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Reports.Payroll.ExportPayrollExcel;

public class ExportPayrollExcelQuery : IRequest<Result<byte[]>>
{
    public int? EmployeeId { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public string SheetName =>
        EmployeeId.HasValue
            ? $"Employee_{EmployeeId}"
            : $"Payroll_{Month}_{Year}";
}