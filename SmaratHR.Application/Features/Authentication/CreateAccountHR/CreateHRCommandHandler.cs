using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.CreateHR;

public class CreateHRCommandHandler
    : IRequestHandler<CreateHRCommand, Result<CreateHRResponse>>
{
    private readonly IIdentityService _identityService;

    public CreateHRCommandHandler(
        IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<CreateHRResponse>> Handle(
        CreateHRCommand request,
        CancellationToken cancellationToken)
    {
        return await _identityService.CreateHRAsync(request);
    }
}