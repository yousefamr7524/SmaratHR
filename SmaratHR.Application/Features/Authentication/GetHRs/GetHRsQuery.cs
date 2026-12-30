using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.GetHRs;

public record GetHRsQuery
    : IRequest<Result<List<GetHRResponse>>>;