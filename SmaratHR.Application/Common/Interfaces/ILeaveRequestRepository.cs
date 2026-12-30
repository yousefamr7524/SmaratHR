using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface ILeaveRequestRepository : IRepository<LeaveRequest>
{
    Task<LeaveRequest?> GetWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<LeaveRequest>> GetEmployeeRequestsAsync(
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<List<LeaveRequest>> GetPendingRequestsAsync(
        CancellationToken cancellationToken = default);

    Task<List<LeaveRequest>> GetApprovedRequestsAsync(
        CancellationToken cancellationToken = default);

    Task<bool> HasOverlappingLeaveAsync(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);
    Task<LeaveRequest?> GetDetailsByIdAsync(
    int id,
    CancellationToken cancellationToken = default);
    Task<List<LeaveRequest>> GetApprovedByMonthAsync(
    int employeeId,
    int year,
    int month,
    CancellationToken cancellationToken = default);
    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetApprovedCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetRejectedCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetCancelledCountAsync(CancellationToken cancellationToken = default);

    Task<int> GetEmployeesOnLeaveTodayAsync(CancellationToken cancellationToken = default);
    Task<List<LeaveRequest>> GetEmployeesOnLeaveTodayDetailsAsync(
    CancellationToken cancellationToken = default);


}