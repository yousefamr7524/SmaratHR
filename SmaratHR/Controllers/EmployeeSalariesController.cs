using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.EmployeeSalaries.Commands.AssignEmployeeSalary;
using SmaratHR.Application.Features.EmployeeSalaries.Commands.ChangeEmployeeSalary;
using SmaratHR.Application.Features.EmployeeSalaries.Queries.GetCurrentEmployeeSalary;
using SmaratHR.Application.Features.EmployeeSalaries.Queries.GetEmployeeSalaryHistory;

namespace SmaratHR.API.Controllers;

[Route("api/v1/employee-salaries")]
[ApiController]
[Authorize(Roles = "HR,SuperAdmin")]
public class EmployeeSalariesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeSalariesController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignSalary(
        AssignEmployeeSalaryCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("change")]
    public async Task<IActionResult> ChangeSalary(
        ChangeEmployeeSalaryCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("{employeeId:int}/current")]
    public async Task<IActionResult> GetCurrentSalary(
        int employeeId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCurrentEmployeeSalaryQuery(employeeId),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok(result);
    }

    [HttpGet("{employeeId:int}/history")]
    public async Task<IActionResult> GetSalaryHistory(
        int employeeId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeeSalaryHistoryQuery(employeeId),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
}