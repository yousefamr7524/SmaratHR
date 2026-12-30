using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface ISalaryStructureRepository
    : IRepository<SalaryStructure>
{
    Task<List<SalaryStructure>> GetActiveAsync(
        CancellationToken cancellationToken = default);

    Task<SalaryStructure?> GetActiveByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        string name,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(
    string name,
    int excludeId,
    CancellationToken cancellationToken = default);
    Task<bool> HasEmployeesAsync(
    int salaryStructureId,
    CancellationToken cancellationToken = default);
}