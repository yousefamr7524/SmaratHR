using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.CreatePublicHoliday;

public sealed record CreatePublicHolidayCommand(
    string Name,
    DateOnly Date,
    bool IsRecurring)
    : IRequest<Result<int>>;