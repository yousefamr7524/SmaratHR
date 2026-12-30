using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.Authentication.CreateHR;
using SmaratHR.Application.Features.Authentication.DisableHR;
using SmaratHR.Application.Features.Authentication.EnableHR;
using SmaratHR.Application.Features.Authentication.GetHRById;
using SmaratHR.Application.Features.Authentication.GetHRs;
using SmaratHR.Application.Features.Authentication.Login;
using SmaratHR.Infrastructure.Identity;

namespace SmaratHR.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

  
    [HttpPost("create-hr")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public async Task<IActionResult> CreateHR(
        [FromBody] CreateHRCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Created(string.Empty, result);
    }

  
    [HttpGet("hr-users")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public async Task<IActionResult> GetHRs(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetHRsQuery(),
            cancellationToken);

        return Ok(result);
    }

    
    [HttpPut("hr-users/{id}/disable")]
    [Authorize(Roles = Roles.SuperAdmin)]
    public async Task<IActionResult> DisableHR(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DisableHRCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return NoContent();
    }
    
    [HttpPut("hr-users/{id}/enable")]
    [Authorize(Roles = Roles.SuperAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EnableHR(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new EnableHRCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return NoContent();
    }
  
    [HttpGet("hr-users/{id}")]
    [Authorize(Roles = Roles.SuperAdmin)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHRById(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetHRByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok(result);
    }
}