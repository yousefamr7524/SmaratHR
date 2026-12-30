using Microsoft.AspNetCore.Identity;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Employee? Employee { get; set; }
}