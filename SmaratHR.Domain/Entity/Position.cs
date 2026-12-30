using SmaratHR.Domain.Common;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Entity;

public class Position : BaseEntity
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    // FK
    public int DepartmentId { get; set; }

    // Navigation
    public Department Department { get; set; } = null!;

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}