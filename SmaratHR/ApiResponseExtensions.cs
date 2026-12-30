using Microsoft.AspNetCore.Mvc;
using SmaratHR.API.Common;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.API.Extensions;

public static class ApiResponseExtensions
{
    public static IActionResult ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller,
        string successMessage = "")
    {
        if (result.IsFailure)
        {
            return controller.BadRequest(new ApiResponse
            {
                Success = false,
                Message = result.Error.Message,
                Errors = new
                {
                    result.Error.Code,
                    result.Error.Message
                }
            });
        }

        return controller.Ok(new ApiResponse
        {
            Success = true,
            Message = successMessage,
            Data = result.Value
        });
    }
}