using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.Positions.Commands.CreatePosition;
using SmaratHR.Application.Features.Positions.Commands.DeletePosition;
using SmaratHR.Application.Features.Positions.Commands.UpdatePosition;
using SmaratHR.Application.Features.Positions.Queries.GetPositionById;
using SmaratHR.Application.Features.Positions.Queries.GetPositions;

namespace SmaratHR.API.Controllers;

[Route("api/v1/positions")]
[ApiController]
[Authorize(Roles = "SuperAdmin,HR")]
public class PositionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PositionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(
        CreatePositionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            result);
    }

   
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPositionsQuery(),
            cancellationToken);

        return Ok(result);
    }

  
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPositionByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok(result);
    }

  
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdatePositionCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest("Route id does not match request id.");

        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

   
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeletePositionCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }
}