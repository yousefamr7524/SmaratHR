using SmaratHR.Application.Features.Authentication.Login;

namespace SmaratHR.Application.Common.Models;

public class AuthenticationResult
{
    public bool IsSuccess { get; set; }

    public string? Error { get; set; }

    public JwtTokenResult? Token { get; set; }

    public LoginUserDto? User { get; set; }
}