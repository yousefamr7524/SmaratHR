using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.WorkShifts.Commands.CreateWorkShift;
using SmaratHR.Application.Features.WorkShifts.Commands.DeleteWorkShift;
using SmaratHR.Application.Features.WorkShifts.Commands.UpdateWorkShift;
using SmaratHR.Application.Features.WorkShifts.GetWorkShiftById;
using SmaratHR.Application.Features.WorkShifts.GetWorkShifts;

namespace SmaratHR.API.Controllers;

[Route("api/v1/work-shifts")]
[ApiController]
[Authorize(Roles = "SuperAdmin,HR")]
public class WorkShiftsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkShiftsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateWorkShiftCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(
                nameof(GetById),
                new { id = result.Value },
                result)
            : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateWorkShiftCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        var result = await _mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteWorkShiftCommand(id),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetWorkShiftsQuery(),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetWorkShiftByIdQuery(id),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : NotFound(result);
    }
}