using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.SalaryStructures.Commands.CreateSalaryStructure;
using SmaratHR.Application.Features.SalaryStructures.Commands.DeleteSalaryStructure;
using SmaratHR.Application.Features.SalaryStructures.Commands.UpdateSalaryStructure;
using SmaratHR.Application.Features.SalaryStructures.Queries.GetSalaryStructureById;
using SmaratHR.Application.Features.SalaryStructures.Queries.GetSalaryStructures;

namespace SmaratHR.API.Controllers;

[Route("api/v1/salary-structures")]
[ApiController]
[Authorize(Roles = "HR,SuperAdmin")]
public class SalaryStructuresController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalaryStructuresController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateSalaryStructureCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateSalaryStructureCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest();

        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteSalaryStructureCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetSalaryStructuresQuery(),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetSalaryStructureByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok(result);
    }
}