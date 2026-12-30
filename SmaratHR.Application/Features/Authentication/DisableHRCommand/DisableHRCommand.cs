using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.DisableHR;

public record DisableHRCommand(
    string UserId
) : IRequest<Result>;