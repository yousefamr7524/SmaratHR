using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Entity;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class DepartmentRepository
    : Repository<Department>, IDepartmentRepository
{
    public DepartmentRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Department?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(
            x => x.Name == name,
            cancellationToken);
    }
    public async Task<int> GetTotalDepartmentsAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(cancellationToken);
    }

    public async Task<Department?> GetLargestDepartmentAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.employees)
            .OrderByDescending(x => x.employees.Count)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Department?> GetSmallestDepartmentAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.employees)
            .OrderBy(x => x.employees.Count)
            .FirstOrDefaultAsync(cancellationToken);
    }
}