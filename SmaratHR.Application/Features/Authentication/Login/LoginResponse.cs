using SmaratHR.Application.Common.Models;

namespace SmaratHR.Application.Features.Authentication.Login;

public class LoginResponse
{
    public JwtTokenResult Token { get; set; } = default!;

    public LoginUserDto User { get; set; } = default!;
}