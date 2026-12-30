using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.LeaveBalances.Commands.AdjustLeaveBalance;
using SmaratHR.Application.Features.LeaveBalances.Commands.CarryForwardLeaveBalances;
using SmaratHR.Application.Features.LeaveBalances.Commands.InitializeLeaveBalances;
using SmaratHR.Application.Features.LeaveBalances.Queries.GetEmployeeLeaveBalances;
using SmaratHR.Application.Features.LeaveBalances.Queries.GetMyLeaveBalances;

[Route("api/[controller]")]
[ApiController]
public class LeaveBalancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveBalancesController(IMediator mediator)
    {
        _mediator = mediator;
    }

  
    [HttpGet("my")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetMyBalances(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMyLeaveBalancesQuery(),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
  
    [HttpPost("initialize")]
    [Authorize(Roles = "HR,SuperAdmin")]
    public async Task<IActionResult> Initialize(
        InitializeLeaveBalancesCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
    
    [Authorize(Roles = "HR,SuperAdmin")]
    [HttpGet("employee/{employeeId:int}")]
    public async Task<IActionResult> GetEmployeeBalances(
        int employeeId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeeLeaveBalancesQuery(employeeId),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
 
    [Authorize(Roles = "HR,SuperAdmin")]
    [HttpPut("adjust")]
    public async Task<IActionResult> AdjustBalance(
        AdjustLeaveBalanceCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
    
  
    [Authorize(Roles = "HR,SuperAdmin")]
    [HttpPost("carry-forward")]
    public async Task<IActionResult> CarryForward(
        CarryForwardLeaveBalancesCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
}