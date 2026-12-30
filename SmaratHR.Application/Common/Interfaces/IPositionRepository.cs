using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Entity;

namespace SmaratHR.Application.Common.Interfaces;

public interface IPositionRepository : IRepository<Position>
{
    Task<Position?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
    Task<List<Position>> GetAllWithDepartmentAsync(
    CancellationToken cancellationToken = default);

    Task<Position?> GetByIdWithDepartmentAsync(
        int id,
        CancellationToken cancellationToken = default);
    Task<int> GetTotalPositionsAsync(
    CancellationToken cancellationToken = default);
}