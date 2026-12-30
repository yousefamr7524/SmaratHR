using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Entity;

namespace SmaratHR.Application.Common.Interfaces;

public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
    Task<int> GetTotalDepartmentsAsync(
    CancellationToken cancellationToken = default);

    Task<Department?> GetLargestDepartmentAsync(
        CancellationToken cancellationToken = default);

    Task<Department?> GetSmallestDepartmentAsync(
        CancellationToken cancellationToken = default);
}