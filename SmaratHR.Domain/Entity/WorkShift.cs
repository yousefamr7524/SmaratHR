using SmaratHR.Domain.Common;

namespace SmaratHR.Domain.Entities;

public class WorkShift : BaseEntity
{
    public string Name { get; set; } = null!;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int GracePeriodMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}