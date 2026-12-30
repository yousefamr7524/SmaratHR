using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface ILeaveBalanceRepository
    : IRepository<LeaveBalance>
{
    Task<LeaveBalance?> GetByEmployeeAndTypeAsync(
        int employeeId,
        int leaveTypeId,
        CancellationToken cancellationToken = default);

    Task<List<LeaveBalance>> GetEmployeeBalancesAsync(
        int employeeId,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(
    int employeeId,
    CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<LeaveBalance> balances,
        CancellationToken cancellationToken = default);
    Task<List<LeaveBalance>> GetAllWithLeaveTypeAsync(
    CancellationToken cancellationToken = default);

}