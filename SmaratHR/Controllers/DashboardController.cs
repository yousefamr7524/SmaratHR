using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.Dashboard.Queries.GetEmployeeDashboard;
using SmaratHR.Application.Features.Dashboard.Queries.GetHRDashboard;
using SmaratHR.Infrastructure.Identity;

namespace SmaratHR.API.Controllers;

[Route("api/dashboard")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public DashboardController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    #region HR Dashboard

    [HttpGet("hr")]
    [Authorize(Roles = $"{Roles.SuperAdmin},{Roles.HR}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetHRDashboard(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetHRDashboardQuery(),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    #endregion

    #region Employee Dashboard

    [HttpGet("employee")]
    [Authorize(Roles = $"{Roles.Employee}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetEmployeeDashboard(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeeDashboardQuery(),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    #endregion
}