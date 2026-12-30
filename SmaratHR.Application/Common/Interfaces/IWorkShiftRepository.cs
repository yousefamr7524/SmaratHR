using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IWorkShiftRepository
    : IRepository<WorkShift>
{
    Task<WorkShift?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        string name,
        CancellationToken cancellationToken = default);

    Task<List<WorkShift>> GetActiveShiftsAsync(
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByTimeAsync(
    TimeOnly startTime,
    TimeOnly endTime,
    CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(
    int id,
    string name,
    CancellationToken cancellationToken = default);

    Task<bool> ExistsByTimeAsync(
        int id,
        TimeOnly startTime,
        TimeOnly endTime,
        CancellationToken cancellationToken = default);
    Task<bool> HasEmployeesAsync(
    int workShiftId,
    CancellationToken cancellationToken = default);
    Task<int> GetTotalWorkShiftsAsync(
    CancellationToken cancellationToken = default);
}
