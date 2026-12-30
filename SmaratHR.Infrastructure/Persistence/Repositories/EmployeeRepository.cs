using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class EmployeeRepository
    : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Employee?> GetByEmployeeCodeAsync(
        string employeeCode,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(
            x => x.EmployeeCode == employeeCode,
            cancellationToken);
    }

    public async Task<Employee?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(
            x => x.Email == email,
            cancellationToken);
    }

    public async Task<Employee?> GetWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.Manager)
            .Include(x => x.WorkShift)
            .FirstOrDefaultAsync(
                x => x.Id == id && !x.IsDeleted,
                cancellationToken);
    }

    public async Task<List<Employee>> GetAllWithDetailsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.Manager)
            .Include(x => x.WorkShift)
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.EmployeeCode)
            .ToListAsync(cancellationToken);
    }
    public async Task<Employee?> GetByApplicationUserIdAsync(
    string applicationUserId,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(
            x => x.ApplicationUserId == applicationUserId &&
                 !x.IsDeleted,
            cancellationToken);
    }
    public async Task<List<Employee>> GetActiveEmployeesAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.WorkShift)
            .Where(x =>
                !x.IsDeleted &&
                x.Status == EmployeeStatus.Active)
            .OrderBy(x => x.EmployeeCode)
            .ToListAsync(cancellationToken);
    }
    public async Task<int> GetTotalEmployeesAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(
                x => !x.IsDeleted,
                cancellationToken);
    }

    public async Task<int> GetActiveEmployeesCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(
                x =>
                    !x.IsDeleted &&
                    x.Status == EmployeeStatus.Active,
                cancellationToken);
    }

    public async Task<int> GetInactiveEmployeesCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(
                x =>
                    !x.IsDeleted &&
                    x.Status != EmployeeStatus.Active,
                cancellationToken);
    }

    public async Task<int> GetManagersCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(
                x =>
                    !x.IsDeleted &&
                    x.TeamMembers.Any(),
                cancellationToken);
    }

    public async Task<int> GetMaleEmployeesCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(
                x =>
                    !x.IsDeleted &&
                    x.Gender == Gender.Male,
                cancellationToken);
    }

    public async Task<int> GetFemaleEmployeesCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(
                x =>
                    !x.IsDeleted &&
                    x.Gender == Gender.Female,
                cancellationToken);
    }

    public async Task<int> GetNewEmployeesThisMonthCountAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow;

        return await _dbSet
            .CountAsync(
                x =>
                    !x.IsDeleted &&
                    x.JoiningDate.Month == today.Month &&
                    x.JoiningDate.Year == today.Year,
                cancellationToken);
    }
    public async Task<List<Employee>> GetRecentlyJoinedEmployeesAsync(
    int count,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Department)
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.JoiningDate)
            .Take(count)
            .ToListAsync(cancellationToken);
    }
    public async Task<List<Employee>> GetLateEmployeesTodayAsync(
    CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _context.Attendances
            .Where(x =>
                x.Date == today &&
                x.LateMinutes > 0)
            .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
            .Select(x => x.Employee)
            .ToListAsync(cancellationToken);
    }
    public async Task<Employee?> GetEmployeeDashboardAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.WorkShift)
            .FirstOrDefaultAsync(
                x => x.Id == employeeId,
                cancellationToken);
    }
    public async Task<(List<Employee> Employees, int TotalCount)> GetPagedAsync(
       int pageNumber,
       int pageSize,
       string? search,
       string? sortBy,
       string? sortDirection,
       CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(x => x.Department)
            .Include(x => x.Position)
            .Include(x => x.Manager)
            .Include(x => x.WorkShift)
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            query = query.Where(x =>
                x.EmployeeCode.Contains(search) ||
                x.FirstName.Contains(search) ||
                x.LastName.Contains(search) ||
                x.Email.Contains(search) ||
                x.MobileNumber.Contains(search) ||
                x.Department.Name.Contains(search) ||
                x.Position.Name.Contains(search));
        }

        query = (sortBy?.ToLower(), sortDirection?.ToLower()) switch
        {
            ("firstname", "desc") => query.OrderByDescending(x => x.FirstName),
            ("firstname", _) => query.OrderBy(x => x.FirstName),

            ("lastname", "desc") => query.OrderByDescending(x => x.LastName),
            ("lastname", _) => query.OrderBy(x => x.LastName),

            ("email", "desc") => query.OrderByDescending(x => x.Email),
            ("email", _) => query.OrderBy(x => x.Email),

            ("joiningdate", "desc") => query.OrderByDescending(x => x.JoiningDate),
            ("joiningdate", _) => query.OrderBy(x => x.JoiningDate),

            ("department", "desc") => query.OrderByDescending(x => x.Department.Name),
            ("department", _) => query.OrderBy(x => x.Department.Name),

            ("position", "desc") => query.OrderByDescending(x => x.Position.Name),
            ("position", _) => query.OrderBy(x => x.Position.Name),

            ("status", "desc") => query.OrderByDescending(x => x.Status),
            ("status", _) => query.OrderBy(x => x.Status),

            ("employeecode", "desc") => query.OrderByDescending(x => x.EmployeeCode),

            _ => query.OrderBy(x => x.EmployeeCode)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var employees = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (employees, totalCount);
    }  
}