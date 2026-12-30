namespace SmaratHR.Application.Common.Interfaces;

public interface ICurrentUser2Service
{
    string? UserId { get; }

    string? IpAddress { get; }

    string? UserAgent { get; }
}