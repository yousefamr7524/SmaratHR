using SmaratHR.Application.Features.Reports.Payroll;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IPayrollRepository
    : IRepository<Payroll>
{
    Task<bool> ExistsAsync(
        int employeeId,
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task<Payroll?> GetEmployeePayrollAsync(
        int employeeId,
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task<List<Payroll>> GetEmployeePayrollsAsync(
        int employeeId,
        CancellationToken cancellationToken = default);

    Task<List<Payroll>> GetByMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task<List<Payroll>> GetByYearAsync(
        int year,
        CancellationToken cancellationToken = default);

    Task<Payroll?> GetWithEmployeeAsync(
        int payrollId,
        CancellationToken cancellationToken = default);

    Task<List<Payroll>> GetAllWithEmployeeAsync(
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<Payroll> payrolls,
        CancellationToken cancellationToken = default);

    Task<bool> IsPayrollPaidAsync(
        int payrollId,
        CancellationToken cancellationToken = default);
    Task<Payroll?> GetDetailsByIdAsync(
    int payrollId,
    CancellationToken cancellationToken = default);
    Task<List<Payroll>> GetDraftPayrollsAsync(
    int year,
    int month,
    CancellationToken cancellationToken = default);
    Task<List<Payroll>> GetApprovedPayrollsAsync(
    int year,
    int month,
    CancellationToken cancellationToken = default);
    Task<int> GetDraftPayrollsAsync(CancellationToken cancellationToken = default);

    Task<int> GetApprovedPayrollsAsync(CancellationToken cancellationToken = default);

    Task<int> GetPaidPayrollsAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetMonthlyPayrollCostAsync(CancellationToken cancellationToken = default);
    Task<Payroll?> GetLatestPayrollAsync(
    int employeeId,
    CancellationToken cancellationToken = default);
    Task<List<PayrollReportDto>> GetPayrollReportAsync(
    int? employeeId,
    int month,
    int year,
    CancellationToken cancellationToken = default);
}