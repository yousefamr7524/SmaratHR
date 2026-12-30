using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class LeaveTypeRepository
    : Repository<LeaveType>, ILeaveTypeRepository
{
    public LeaveTypeRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<LeaveType?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(
            x => x.Name == name,
            cancellationToken);
    }
    public async Task<bool> IsInUseAsync(
    int leaveTypeId,
    CancellationToken cancellationToken = default)
    {
        return await _context.LeaveRequests
                .AnyAsync(x => x.LeaveTypeId == leaveTypeId, cancellationToken)
            || await _context.LeaveBalances
                .AnyAsync(x => x.LeaveTypeId == leaveTypeId, cancellationToken);
    }
    public async Task<List<LeaveType>> GetActiveAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }
}