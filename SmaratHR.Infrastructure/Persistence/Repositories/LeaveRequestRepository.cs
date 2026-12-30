using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class LeaveRequestRepository
    : Repository<LeaveRequest>, ILeaveRequestRepository
{
    public LeaveRequestRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<LeaveRequest?> GetWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .Include(x => x.ApprovedBy)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<List<LeaveRequest>> GetEmployeeRequestsAsync(
    int employeeId,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.LeaveType)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.CreateAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<LeaveRequest>> GetPendingRequestsAsync(
     CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
            .Include(x => x.Employee)
                .ThenInclude(x => x.Position)
            .Include(x => x.LeaveType)
            .OrderBy(x => x.StartDate)
            .Where(x => x.Status == LeaveRequestStatus.Pending)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<LeaveRequest>> GetApprovedRequestsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .Where(x => x.Status == LeaveRequestStatus.Approved)
            .OrderByDescending(x => x.ApprovedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasOverlappingLeaveAsync(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x =>
                x.EmployeeId == employeeId &&
                x.Status != LeaveRequestStatus.Rejected &&
                x.Status != LeaveRequestStatus.Cancelled &&
                startDate <= x.EndDate &&
                endDate >= x.StartDate,
            cancellationToken);
    }
    public async Task<LeaveRequest?> GetDetailsByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
            .Include(x => x.Employee)
                .ThenInclude(x => x.Position)
            .Include(x => x.LeaveType)
            .Include(x => x.ApprovedBy)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<List<LeaveRequest>> GetApprovedByMonthAsync(
    int employeeId,
    int year,
    int month,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.LeaveType)
            .Where(x =>
                x.EmployeeId == employeeId &&
                x.Status == LeaveRequestStatus.Approved &&
                (
                    (x.StartDate.Year == year && x.StartDate.Month == month) ||
                    (x.EndDate.Year == year && x.EndDate.Month == month)
                ))
            .ToListAsync(cancellationToken);
    }
    public async Task<int> GetPendingCountAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Status == LeaveRequestStatus.Pending,
            cancellationToken);
    }

    public async Task<int> GetApprovedCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Status == LeaveRequestStatus.Approved,
            cancellationToken);
    }

    public async Task<int> GetRejectedCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Status == LeaveRequestStatus.Rejected,
            cancellationToken);
    }

    public async Task<int> GetCancelledCountAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Status == LeaveRequestStatus.Cancelled,
            cancellationToken);
    }

    public async Task<int> GetEmployeesOnLeaveTodayAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _dbSet
            .Where(x =>
                x.Status == LeaveRequestStatus.Approved &&
                today >= x.StartDate &&
                today <= x.EndDate)
            .Select(x => x.EmployeeId)
            .Distinct()
            .CountAsync(cancellationToken);
    }
    public async Task<List<LeaveRequest>> GetEmployeesOnLeaveTodayDetailsAsync(
    CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _dbSet
            .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
            .Include(x => x.LeaveType)
            .Where(x =>
                x.Status == LeaveRequestStatus.Approved &&
                today >= x.StartDate &&
                today <= x.EndDate)
            .OrderBy(x => x.EndDate)
            .ToListAsync(cancellationToken);
    }

}