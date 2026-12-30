using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface ILeaveTypeRepository
    : IRepository<LeaveType>
{
    Task<LeaveType?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
    Task<bool> IsInUseAsync(
    int leaveTypeId,
    CancellationToken cancellationToken = default);
    Task<List<LeaveType>> GetActiveAsync(
    CancellationToken cancellationToken = default);
}