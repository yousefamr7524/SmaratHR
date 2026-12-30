using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.LeaveRequests.Commands.ApproveLeaveRequest;
using SmaratHR.Application.Features.LeaveRequests.Commands.CancelLeaveRequest;
using SmaratHR.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;
using SmaratHR.Application.Features.LeaveRequests.Commands.RejectLeaveRequest;
using SmaratHR.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;
using SmaratHR.Application.Features.LeaveRequests.Queries.GetMyLeaveRequests;
using SmaratHR.Application.Features.LeaveRequests.Queries.GetPendingLeaveRequests;

namespace SmaratHR.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LeaveRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Create(
        [FromForm] CreateLeaveRequestCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            result);
    }

 
    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Cancel(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CancelLeaveRequestCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

 
    [HttpPatch("{id:int}/approve")]
    [Authorize(Roles = "HR,SuperAdmin")]
    public async Task<IActionResult> Approve(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ApproveLeaveRequestCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

   
    [HttpPatch("{id:int}/reject")]
    [Authorize(Roles = "HR,SuperAdmin")]
    public async Task<IActionResult> Reject(
        int id,
        [FromBody] RejectLeaveRequestCommand command,
        CancellationToken cancellationToken)
    {
        var request = command with
        {
            LeaveRequestId = id
        };

        var result = await _mediator.Send(
            request,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

 
    [HttpGet("pending")]
    [Authorize(Roles = "HR,SuperAdmin")]
    public async Task<IActionResult> GetPending(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPendingLeaveRequestsQuery(),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

 
    [HttpGet("my")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetMyRequests(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMyLeaveRequestsQuery(),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

  
    [HttpGet("{id:int}")]
    [Authorize(Roles = "HR,SuperAdmin")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetLeaveRequestByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }
}