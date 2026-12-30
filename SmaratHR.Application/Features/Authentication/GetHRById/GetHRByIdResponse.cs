namespace SmaratHR.Application.Features.Authentication.GetHRById;

public sealed class GetHRByIdResponse
{
    public string Id { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}