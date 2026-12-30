using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Entity;
using SmaratHR.Infrastructure.Identity;

namespace SmaratHR.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Position> Positions => Set<Position>();

    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();

    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();

    public DbSet<PublicHoliday> PublicHolidays => Set<PublicHoliday>();

    public DbSet<Attendance> Attendances => Set<Attendance>();

    public DbSet<SalaryStructure> SalaryStructures => Set<SalaryStructure>();

    public DbSet<EmployeeSalary> EmployeeSalaries => Set<EmployeeSalary>();

    public DbSet<WorkShift> WorkShifts => Set<WorkShift>();

    public DbSet<Payroll> Payrolls => Set<Payroll>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }


    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e =>
                e.Entity is Domain.Common.BaseEntity &&
                (
                    e.State == EntityState.Added ||
                    e.State == EntityState.Modified
                ))
            .ToList();

        foreach (var entry in entries)
        {
            var entity =
                (Domain.Common.BaseEntity)entry.Entity;

            entity.UpdateAt = DateTime.UtcNow;

            if (entry.State == EntityState.Added)
            {
                entity.CreateAt = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(
            cancellationToken);
    }
}