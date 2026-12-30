namespace SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidayById;

public sealed class PublicHolidayDetailsResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly Date { get; set; }

    public bool IsRecurring { get; set; }
}