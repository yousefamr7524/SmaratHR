using SmaratHR.Application.Common.Models;

namespace SmaratHR.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    JwtTokenResult GenerateToken(JwtUser user);
}