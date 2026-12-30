using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.GetHRById;

public class GetHRByIdQueryHandler
    : IRequestHandler<GetHRByIdQuery, Result<GetHRByIdResponse>>
{
    private readonly IIdentityService _identityService;

    public GetHRByIdQueryHandler(
        IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<GetHRByIdResponse>> Handle(
        GetHRByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _identityService.GetHRByIdAsync(request.UserId);
    }
}