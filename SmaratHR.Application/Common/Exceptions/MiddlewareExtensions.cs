using Microsoft.AspNetCore.Builder;
using SmaratHR.API.Middlewares;

namespace SmaratHR.API.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionMiddleware>();
    }
}