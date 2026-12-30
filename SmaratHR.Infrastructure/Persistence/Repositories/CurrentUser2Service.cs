using Microsoft.AspNetCore.Http;
using SmaratHR.Application.Common.Interfaces;
using System.Security.Claims;

namespace SmaratHR.Infrastructure.Services;

public class CurrentUser2Service : ICurrentUser2Service
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser2Service(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId =>
        _httpContextAccessor.HttpContext?
            .User?
            .FindFirstValue(ClaimTypes.NameIdentifier);

    public string? IpAddress =>
        _httpContextAccessor.HttpContext?
            .Connection?
            .RemoteIpAddress?
            .ToString();

    public string? UserAgent =>
        _httpContextAccessor.HttpContext?
            .Request?
            .Headers["User-Agent"]
            .ToString();
}