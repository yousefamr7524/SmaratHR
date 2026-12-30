using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.UpdatePublicHoliday;

public sealed record UpdatePublicHolidayCommand(
    int Id,
    string Name,
    DateOnly Date,
    bool IsRecurring)
    : IRequest<Result>;