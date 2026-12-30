using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class WorkShiftRepository
    : Repository<WorkShift>, IWorkShiftRepository
{
    public WorkShiftRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<WorkShift?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(
                x => x.Name == name,
                cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(
                x => x.Name == name,
                cancellationToken);
    }

    public async Task<List<WorkShift>> GetActiveShiftsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.IsActive)
            .OrderBy(x => x.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByTimeAsync(
        TimeOnly startTime,
        TimeOnly endTime,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(
                x => x.StartTime == startTime && x.EndTime == endTime,
                cancellationToken);
    }
    public async Task<bool> ExistsAsync(
    int id,
    string name,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x =>
                x.Id != id &&
                x.Name == name,
            cancellationToken);
    }
    public async Task<bool> ExistsByTimeAsync(
    int id,
    TimeOnly startTime,
    TimeOnly endTime,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x =>
                x.Id != id &&
                x.StartTime == startTime &&
                x.EndTime == endTime,
            cancellationToken);
    }
    public async Task<bool> HasEmployeesAsync(
    int workShiftId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AnyAsync(
                x => x.WorkShiftId == workShiftId,
                cancellationToken);
    }
    public async Task<int> GetTotalWorkShiftsAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(cancellationToken);
    }
}