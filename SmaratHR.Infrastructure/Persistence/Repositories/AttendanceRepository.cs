using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class AttendanceRepository
    : Repository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Attendance?> GetEmployeeAttendanceByDateAsync(
        int employeeId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(
                x => x.EmployeeId == employeeId &&
                     x.Date == date,
                cancellationToken);
    }

    public async Task<List<Attendance>> GetEmployeeAttendancesAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Attendance>> GetBetweenDatesAsync(
        int employeeId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x =>
                x.EmployeeId == employeeId &&
                x.Date >= from &&
                x.Date <= to)
            .OrderBy(x => x.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        int employeeId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(
                x => x.EmployeeId == employeeId &&
                     x.Date == date,
                cancellationToken);
    }
    public async Task<decimal> GetOvertimeHoursAsync(
    int employeeId,
    int month,
    int year,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x =>
                x.EmployeeId == employeeId &&
                x.Date.Month == month &&
                x.Date.Year == year)
            .SumAsync(
                x => (decimal?)x.OvertimeMinutes,
                cancellationToken) / 60m
            ?? 0;
    }

    public Task<int> GetLateMinutesAsync(int employeeId, int month, int year, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
    public async Task<List<Attendance>> GetMonthlyAttendanceAsync(
    int employeeId,
    int year,
    int month,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x =>
                x.EmployeeId == employeeId &&
                x.Date.Year == year &&
                x.Date.Month == month)
            .ToListAsync(cancellationToken);
    }
    public async Task<int> GetPresentTodayAsync(
    CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _dbSet.CountAsync(
            x => x.Date == today &&
                 x.Status == AttendanceStatus.Present,
            cancellationToken);
    }

    public async Task<int> GetAbsentTodayAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _dbSet.CountAsync(
            x => x.Date == today &&
                 x.Status == AttendanceStatus.Absent,
            cancellationToken);
    }

    public async Task<int> GetLateTodayAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _dbSet.CountAsync(
            x => x.Date == today &&
                 x.LateMinutes > 0,
            cancellationToken);
    }

    public async Task<decimal> GetAverageWorkingHoursTodayAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var result = await _dbSet
            .Where(x => x.Date == today)
            .AverageAsync(
                x => (decimal?)x.WorkingHours,
                cancellationToken);

        return result ?? 0;
    }
    public async Task<List<Attendance>> GetLateAttendancesTodayAsync(
    CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _dbSet
            .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
            .Where(x =>
                x.Date == today &&
                x.LateMinutes > 0)
            .OrderByDescending(x => x.LateMinutes)
            .ToListAsync(cancellationToken);
    }

    public async Task<Attendance?> GetTodayAttendanceAsync(
    int employeeId,
    CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _dbSet
            .FirstOrDefaultAsync(
                x =>
                    x.EmployeeId == employeeId &&
                    x.Date == today,
                cancellationToken);
    }
}