using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.EnableHR;

public class EnableHRCommandHandler
    : IRequestHandler<EnableHRCommand, Result<bool>>
{
    private readonly IIdentityService _identityService;

    public EnableHRCommandHandler(
        IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<bool>> Handle(
        EnableHRCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.EnableHRAsync(request.UserId);
    }
}