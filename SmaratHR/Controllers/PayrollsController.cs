using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.Payrolls.Commands.ApprovePayroll;
using SmaratHR.Application.Features.Payrolls.Commands.BulkApprovePayroll;
using SmaratHR.Application.Features.Payrolls.Commands.BulkGeneratePayroll;
using SmaratHR.Application.Features.Payrolls.Commands.BulkPayPayroll;
using SmaratHR.Application.Features.Payrolls.Commands.PayPayroll;
using SmaratHR.Application.Features.Payrolls.Queries.GetEmployeePayrollHistory;
using SmaratHR.Application.Features.Payrolls.Queries.GetMonthlyPayrolls;
using SmaratHR.Application.Features.Payrolls.Queries.GetPayrollById;


namespace SmaratHR.API.Controllers;

[Route("api/payrolls")]
[ApiController]
[Authorize(Roles = "SuperAdmin,HR")]
public class PayrollsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PayrollsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #region Generate

    [HttpPost("generate")]
    public async Task<IActionResult> Generate(
        GeneratePayrollCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPost("bulk-generate")]
    public async Task<IActionResult> BulkGenerate(
        BulkGeneratePayrollCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    #endregion

    #region Approve

    [HttpPut("{id:int}/approve")]
    public async Task<IActionResult> Approve(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ApprovePayrollCommand(id),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPut("bulk-approve")]
    public async Task<IActionResult> BulkApprove(
        BulkApprovePayrollCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    #endregion

    #region Pay

    [HttpPut("{id:int}/pay")]
    public async Task<IActionResult> Pay(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new PayPayrollCommand(id),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPut("bulk-pay")]
    public async Task<IActionResult> BulkPay(
        BulkPayPayrollCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    #endregion

    #region Queries

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPayrollByIdQuery(id),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : NotFound(result);
    }

    [HttpGet("employee/{employeeId:int}")]
    public async Task<IActionResult> GetEmployeePayrolls(
        int employeeId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeePayrollHistoryQuery(employeeId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : NotFound(result);
    }

    [HttpGet("month")]
    public async Task<IActionResult> GetByMonth(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMonthlyPayrollsQuery(year, month),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    #endregion
}