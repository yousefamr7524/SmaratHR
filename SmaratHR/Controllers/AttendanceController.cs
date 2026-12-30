using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.Attendances.Commands.CheckIn;
using SmaratHR.Application.Features.Attendances.Commands.CheckOut;
using SmaratHR.Application.Features.Attendances.Commands.DeleteAttendance;
using SmaratHR.Application.Features.Attendances.Commands.UpdateAttendance;
using SmaratHR.Application.Features.Attendances.Queries.GetEmployeeAttendance;
using SmaratHR.Application.Features.Attendances.Queries.GetMyAttendance;

namespace SmaratHR.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AttendanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public AttendanceController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    
    [Authorize(Roles = "HR,SuperAdmin")]
    [HttpPost("check-in")]
    public async Task<IActionResult> CheckIn(
        CheckInCommand command,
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
    [HttpPost("check-out")]
    public async Task<IActionResult> CheckOut(
        CheckOutCommand command,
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
    [HttpPut]
    public async Task<IActionResult> Update(
        UpdateAttendanceCommand command,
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
    [HttpDelete("{attendanceId:int}")]
    public async Task<IActionResult> Delete(
        int attendanceId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteAttendanceCommand(attendanceId),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

   
    [Authorize(Roles = "HR,SuperAdmin")]
    [HttpGet("employee/{employeeId:int}")]
    public async Task<IActionResult> GetEmployeeAttendance(
        int employeeId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeeAttendanceQuery(employeeId),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

   
    [Authorize(Roles = "Employee")]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyAttendance(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMyAttendanceQuery(),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
}      