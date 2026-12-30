using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.GetHRs;

public class GetHRsQueryHandler
    : IRequestHandler<GetHRsQuery, Result<List<GetHRResponse>>>
{
    private readonly IIdentityService _identityService;

    public GetHRsQueryHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<List<GetHRResponse>>> Handle(
        GetHRsQuery request,
        CancellationToken cancellationToken)
    {
        return await _identityService.GetHRsAsync();
    }
}