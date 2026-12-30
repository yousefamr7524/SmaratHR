using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.PublicHolidays.Errors;

public static class PublicHolidayErrors
{
    public static readonly Error NotFound =
        new(
            "PublicHoliday.NotFound",
            "Public holiday was not found.");

    public static readonly Error DuplicateDate =
        new(
            "PublicHoliday.DuplicateDate",
            "A public holiday already exists on this date.");

    public static readonly Error DuplicateName =
        new(
            "PublicHoliday.DuplicateName",
            "A public holiday with the same name already exists.");
}