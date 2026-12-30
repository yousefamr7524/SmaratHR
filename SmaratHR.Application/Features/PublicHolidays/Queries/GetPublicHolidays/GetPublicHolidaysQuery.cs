using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidays;

public sealed record GetPublicHolidaysQuery
    : IRequest<Result<List<PublicHolidayResponse>>>;