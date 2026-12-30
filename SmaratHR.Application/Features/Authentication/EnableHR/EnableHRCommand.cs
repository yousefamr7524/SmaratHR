using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.EnableHR;

public record EnableHRCommand(string UserId)
    : IRequest<Result<bool>>;