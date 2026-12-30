using SmaratHR.Domain.Common;

public class PublicHoliday : BaseEntity
{
    public string Name { get; set; } = null!;

    public DateOnly Date { get; set; }

    public bool IsRecurring { get; set; }
}