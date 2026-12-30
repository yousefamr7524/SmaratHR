using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.DeletePublicHoliday;

public sealed record DeletePublicHolidayCommand(
    int Id)
    : IRequest<Result>;