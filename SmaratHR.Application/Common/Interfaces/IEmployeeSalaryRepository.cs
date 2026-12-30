using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IEmployeeSalaryRepository
    : IRepository<EmployeeSalary>
{
    Task<EmployeeSalary?> GetCurrentSalaryAsync(
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<List<EmployeeSalary>> GetSalaryHistoryAsync(
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveSalaryAsync(
        int employeeId,
        CancellationToken cancellationToken = default);
    Task<decimal> GetAverageSalaryAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetHighestSalaryAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetLowestSalaryAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetTotalInsuranceAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetTotalTaxAsync(CancellationToken cancellationToken = default);
}