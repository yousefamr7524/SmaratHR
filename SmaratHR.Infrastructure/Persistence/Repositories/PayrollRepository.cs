using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Features.Reports.Payroll;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class PayrollRepository
    : Repository<Payroll>, IPayrollRepository
{
    public PayrollRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> ExistsAsync(
        int employeeId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x => x.EmployeeId == employeeId &&
                 x.Year == year &&
                 x.Month == month,
            cancellationToken);
    }

    public async Task<Payroll?> GetEmployeePayrollAsync(
        int employeeId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(
                x => x.EmployeeId == employeeId &&
                     x.Year == year &&
                     x.Month == month,
                cancellationToken);
    }

    public async Task<List<Payroll>> GetEmployeePayrollsAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Payroll>> GetByMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .Where(x =>
                x.Year == year &&
                x.Month == month)
            .OrderBy(x => x.Employee.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Payroll>> GetByYearAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .Where(x => x.Year == year)
            .OrderBy(x => x.Month)
            .ThenBy(x => x.Employee.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Payroll?> GetWithEmployeeAsync(
        int payrollId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(
                x => x.Id == payrollId,
                cancellationToken);
    }

    public async Task<List<Payroll>> GetAllWithEmployeeAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ThenBy(x => x.Employee.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsPayrollPaidAsync(
        int payrollId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x => x.Id == payrollId &&
                 x.Status == PayrollStatus.Paid,
            cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<Payroll> payrolls,
        CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(
            payrolls,
            cancellationToken);
    }
    public async Task<Payroll?> GetDetailsByIdAsync(
    int payrollId,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(
                x => x.Id == payrollId,
                cancellationToken);

    }
    public async Task<List<Payroll>> GetDraftPayrollsAsync(
    int year,
    int month,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x =>
                x.Year == year &&
                x.Month == month &&
                x.Status == PayrollStatus.Draft)
            .ToListAsync(cancellationToken);
    }
    public async Task<List<Payroll>> GetApprovedPayrollsAsync(
    int year,
    int month,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x =>
                x.Year == year &&
                x.Month == month &&
                x.Status == PayrollStatus.Approved)
            .ToListAsync(cancellationToken);
    }
    public async Task<int> GetDraftPayrollsAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Status == PayrollStatus.Draft,
            cancellationToken);
    }

    public async Task<int> GetApprovedPayrollsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Status == PayrollStatus.Approved,
            cancellationToken);
    }

    public async Task<int> GetPaidPayrollsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Status == PayrollStatus.Paid,
            cancellationToken);
    }

    public async Task<decimal> GetMonthlyPayrollCostAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow;

        var total = await _dbSet
            .Where(x =>
                x.Year == today.Year &&
                x.Month == today.Month)
            .SumAsync(
                x => (decimal?)x.NetSalary,
                cancellationToken);

        return total ?? 0;
    }
    public async Task<Payroll?> GetLatestPayrollAsync(
    int employeeId,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<List<PayrollReportDto>> GetPayrollReportAsync(
    int? employeeId,
    int month,
    int year,
    CancellationToken cancellationToken = default)
    {
        var query = _context.Payrolls
            .AsNoTracking()
            .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
            .Include(x => x.Employee)
                .ThenInclude(x => x.Position)
            .Where(x => x.Month == month &&
                        x.Year == year);

        if (employeeId.HasValue)
        {
            query = query.Where(x => x.EmployeeId == employeeId.Value);
        }

        return await query
            .OrderBy(x => x.Employee.EmployeeCode)
            .Select(x => new PayrollReportDto
            {
                EmployeeCode = x.Employee.EmployeeCode,

                EmployeeName = x.Employee.FirstName + " " + x.Employee.LastName,

                Department = x.Employee.Department.Name,

                Position = x.Employee.Position.Name,

                BasicSalary = x.BasicSalary,

                HousingAllowance = x.HousingAllowance,

                TransportationAllowance = x.TransportationAllowance,

                OtherAllowance = x.OtherAllowance,

                OvertimeAmount = x.OvertimeAmount,

                LateDeduction = x.LateDeduction,

                LeaveDeduction = x.LeaveDeduction,

                InsuranceDeduction = x.InsuranceDeduction,

                TaxDeduction = x.TaxDeduction,

                GrossSalary = x.GrossSalary,

                NetSalary = x.NetSalary,

                Status = x.Status.ToString()
            })
            .ToListAsync(cancellationToken);
    }
}