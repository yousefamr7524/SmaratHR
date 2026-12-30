using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class LeaveBalanceRepository
    : Repository<LeaveBalance>, ILeaveBalanceRepository
{
    public LeaveBalanceRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<LeaveBalance?> GetByEmployeeAndTypeAsync(
        int employeeId,
        int leaveTypeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.LeaveType)
            .FirstOrDefaultAsync(
                x => x.EmployeeId == employeeId
                  && x.LeaveTypeId == leaveTypeId,
                cancellationToken);
    }

    public async Task<List<LeaveBalance>> GetEmployeeBalancesAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.LeaveType)
            .Where(x => x.EmployeeId == employeeId)
            .ToListAsync(cancellationToken);
    }
    public async Task<bool> ExistsAsync(
    int employeeId,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(x => x.EmployeeId == employeeId,
                cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<LeaveBalance> balances,
        CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(
            balances,
            cancellationToken);
    }
    public async Task<List<LeaveBalance>> GetAllWithLeaveTypeAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.LeaveType)
            .Include(x => x.LeaveType)
.Include(x => x.Employee)
            .ToListAsync(cancellationToken);
    }
}