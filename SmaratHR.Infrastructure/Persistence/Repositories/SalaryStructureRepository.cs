using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class SalaryStructureRepository
    : Repository<SalaryStructure>, ISalaryStructureRepository
{
    public SalaryStructureRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<SalaryStructure>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<SalaryStructure?> GetActiveByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(
                x => x.Id == id &&
                     x.IsActive,
                cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(
                x => x.Name == name,
                cancellationToken);
    }
    public async Task<bool> ExistsByNameAsync(
    string name,
    int excludeId,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x => x.Name == name &&
                 x.Id != excludeId,
            cancellationToken);
    }
    public async Task<bool> HasEmployeesAsync(
    int salaryStructureId,
    CancellationToken cancellationToken = default)
    {
        return await _context.EmployeeSalaries
            .AnyAsync(
                x => x.SalaryStructureId == salaryStructureId &&
                     x.IsActive,
                cancellationToken);
    }
}