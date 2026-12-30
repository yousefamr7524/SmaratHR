using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.DisableHR;

public class DisableHRCommandHandler
    : IRequestHandler<DisableHRCommand, Result>
{
    private readonly IIdentityService _identityService;

    public DisableHRCommandHandler(
        IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result> Handle(
        DisableHRCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.DisableHRAsync(request.UserId);
    }
}