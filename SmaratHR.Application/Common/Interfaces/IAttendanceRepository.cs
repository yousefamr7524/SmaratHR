using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IAttendanceRepository
    : IRepository<Attendance>
{
    Task<Attendance?> GetEmployeeAttendanceByDateAsync(
        int employeeId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<List<Attendance>> GetEmployeeAttendancesAsync(
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<List<Attendance>> GetBetweenDatesAsync(
        int employeeId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        int employeeId,
        DateOnly date,
        CancellationToken cancellationToken = default);
    Task<decimal> GetOvertimeHoursAsync(
    int employeeId,
    int month,
    int year,
    CancellationToken cancellationToken = default);

    Task<int> GetLateMinutesAsync(
        int employeeId,
        int month,
        int year,
        CancellationToken cancellationToken = default);
    Task<List<Attendance>> GetMonthlyAttendanceAsync(
    int employeeId,
    int year,
    int month,
    CancellationToken cancellationToken = default);
    Task<int> GetPresentTodayAsync(CancellationToken cancellationToken = default);

    Task<int> GetAbsentTodayAsync(CancellationToken cancellationToken = default);

    Task<int> GetLateTodayAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetAverageWorkingHoursTodayAsync(CancellationToken cancellationToken = default);
    Task<List<Attendance>> GetLateAttendancesTodayAsync(
    CancellationToken cancellationToken = default);
    Task<Attendance?> GetTodayAttendanceAsync(
    int employeeId,
    CancellationToken cancellationToken = default);
}