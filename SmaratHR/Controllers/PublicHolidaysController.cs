using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.Application.Features.PublicHolidays.Commands.CreatePublicHoliday;
using SmaratHR.Application.Features.PublicHolidays.Commands.DeletePublicHoliday;
using SmaratHR.Application.Features.PublicHolidays.Commands.UpdatePublicHoliday;
using SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidayById;
using SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidays;

namespace SmaratHR.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PublicHolidaysController : ControllerBase
{
    private readonly IMediator _mediator;

    public PublicHolidaysController(IMediator mediator)
    {
        _mediator = mediator;
    }

  
    [Authorize(Roles = "HR,SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreatePublicHolidayCommand command,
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
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdatePublicHolidayCommand command,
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


    [Authorize(Roles = "HR,SuperAdmin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeletePublicHolidayCommand(id),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

  
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPublicHolidaysQuery(),
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(result);

        return Ok(result);
    }

 
    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPublicHolidayByIdQuery(id),
            cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok(result);
    }
}