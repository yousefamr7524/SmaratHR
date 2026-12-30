using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SmaratHR.Application.Features.Employee.Command.Create.Command;
using SmaratHR.Application.Features.Employee.Command.Delete;
using SmaratHR.Application.Features.Employee.Command.Update;

using SmaratHR.Application.Features.EmployeeAccounts.Commands.DisableEmployeeAccount;
using SmaratHR.Application.Features.EmployeeAccounts.Commands.EnableEmployeeAccount;
using SmaratHR.Application.Features.EmployeeAccounts.Commands.ResetEmployeePassword;

using SmaratHR.Application.Features.EmployeeAccounts.Queries.GetEmployeeAccount;
using SmaratHR.Application.Features.Employees.Queries.GetEmployeeById;
using SmaratHR.Application.Features.Employees.Queries.GetEmployees;

namespace SmaratHR.API.Controllers;

[Route("api/v1/employees")]
[ApiController]
[Authorize(Roles = "SuperAdmin,HR")]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] CreateEmployeeCommand command,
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
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "EmployeeCode",
        [FromQuery] string? sortDirection = "asc",
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetEmployeesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                SortBy = sortBy,
                SortDirection = sortDirection
            },
            cancellationToken);

        return Ok(result);
    }

   

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeeByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok(result);
    }

    

    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
     int id,
     [FromForm] UpdateEmployeeCommand command,
     CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest("Route Id doesn't match Body Id.");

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
            new DeleteEmployeeCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

 

    [HttpGet("{id:int}/account")]
    public async Task<IActionResult> GetAccount(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeeAccountQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok(result);
    }

  

    [HttpPut("{id:int}/account/disable")]
    public async Task<IActionResult> DisableAccount(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DisableEmployeeAccountCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

   

    [HttpPut("{id:int}/account/enable")]
    public async Task<IActionResult> EnableAccount(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new EnableEmployeeAccountCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }

 

    [HttpPut("{id:int}/account/reset-password")]
    public async Task<IActionResult> ResetPassword(
        int id,
        [FromBody] ResetEmployeePasswordCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.EmployeeId)
        {
            return BadRequest(
                "Route id does not match request id.");
        }

        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }
}