namespace SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidays;

public sealed class PublicHolidayResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly Date { get; set; }

    public bool IsRecurring { get; set; }
}