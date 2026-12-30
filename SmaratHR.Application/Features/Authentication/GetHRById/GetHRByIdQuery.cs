using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.GetHRById;

public record GetHRByIdQuery(
    string UserId)
    : IRequest<Result<GetHRByIdResponse>>;