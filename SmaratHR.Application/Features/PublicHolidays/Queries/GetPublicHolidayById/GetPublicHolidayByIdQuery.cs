using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidayById;

public sealed record GetPublicHolidayByIdQuery(
    int Id)
    : IRequest<Result<PublicHolidayDetailsResponse>>;