namespace SmaratHR.Application.Common.Models;

public class JwtTokenResult
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public int ExpiresIn { get; set; }

    public string TokenType { get; set; } = "Bearer";
}