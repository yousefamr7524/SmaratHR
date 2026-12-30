using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.Reports.Payroll.ExportPayrollExcel;
using SmaratHR.Application.Features.Reports.Payroll.ExportPayrollPdf;
using SmaratHR.Infrastructure.Identity;

namespace SmaratHR.API.Controllers;

[Route("api/reports")]
[ApiController]
[Authorize(Roles = $"{Roles.SuperAdmin},{Roles.HR}")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("payroll/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExportPayrollPdf(
        [FromQuery] int? employeeId,
        [FromQuery] int month,
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ExportPayrollPdfQuery
            {
                EmployeeId = employeeId,
                Month = month,
                Year = year
            },
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        var fileName = employeeId.HasValue
            ? $"Payroll_Employee_{employeeId}_{month}_{year}.pdf"
            : $"Payroll_{month}_{year}.pdf";

        return File(
            result.Value,
            "application/pdf",
            fileName);
    }

    [HttpGet("payroll/excel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExportPayrollExcel(
        [FromQuery] int? employeeId,
        [FromQuery] int month,
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ExportPayrollExcelQuery
            {
                EmployeeId = employeeId,
                Month = month,
                Year = year
            },
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        var fileName = employeeId.HasValue
            ? $"Payroll_Employee_{employeeId}_{month}_{year}.xlsx"
            : $"Payroll_{month}_{year}.xlsx";

        return File(
            result.Value,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }
}