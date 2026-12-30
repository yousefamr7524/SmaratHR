using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class EmployeeSalaryRepository
    : Repository<EmployeeSalary>, IEmployeeSalaryRepository
{
    public EmployeeSalaryRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<EmployeeSalary?> GetCurrentSalaryAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .Include(x => x.SalaryStructure)
            .FirstOrDefaultAsync(
                x => x.EmployeeId == employeeId &&
                     x.IsActive,
                cancellationToken);
    }

    public async Task<List<EmployeeSalary>> GetSalaryHistoryAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.SalaryStructure)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.EffectiveFrom)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasActiveSalaryAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x => x.EmployeeId == employeeId &&
                 x.IsActive,
            cancellationToken);
    }
    public async Task<decimal> GetAverageSalaryAsync(
    CancellationToken cancellationToken = default)
    {
        var value = await _dbSet
            .Where(x => x.IsActive)
            .AverageAsync(
                x => (decimal?)x.BasicSalary,
                cancellationToken);

        return value ?? 0;
    }

    public async Task<decimal> GetHighestSalaryAsync(
        CancellationToken cancellationToken = default)
    {
        var value = await _dbSet
            .Where(x => x.IsActive)
            .MaxAsync(
                x => (decimal?)x.BasicSalary,
                cancellationToken);

        return value ?? 0;
    }

    public async Task<decimal> GetLowestSalaryAsync(
        CancellationToken cancellationToken = default)
    {
        var value = await _dbSet
            .Where(x => x.IsActive)
            .MinAsync(
                x => (decimal?)x.BasicSalary,
                cancellationToken);

        return value ?? 0;
    }

    public async Task<decimal> GetTotalInsuranceAsync(
        CancellationToken cancellationToken = default)
    {
        var value = await _dbSet
            .Where(x => x.IsActive)
            .SumAsync(
                x => (decimal?)x.InsuranceDeduction,
                cancellationToken);

        return value ?? 0;
    }

    public async Task<decimal> GetTotalTaxAsync(
        CancellationToken cancellationToken = default)
    {
        var value = await _dbSet
            .Where(x => x.IsActive)
            .SumAsync(
                x => (decimal?)x.TaxDeduction,
                cancellationToken);

        return value ?? 0;
    }
}