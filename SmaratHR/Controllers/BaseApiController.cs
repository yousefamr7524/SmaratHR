using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmaratHR.API.Extensions;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IMediator Mediator { get; }

    protected BaseApiController(IMediator mediator)
    {
        Mediator = mediator;
    }

    protected IActionResult HandleResult<T>(
        Result<T> result,
        string message = "")
    {
        return result.ToActionResult(this, message);
    }
}