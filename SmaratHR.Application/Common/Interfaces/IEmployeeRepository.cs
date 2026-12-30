using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByEmployeeCodeAsync(
        string employeeCode,
        CancellationToken cancellationToken = default);

    Task<Employee?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);
    

    Task<Employee?> GetWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<Employee>> GetAllWithDetailsAsync(
        CancellationToken cancellationToken = default);
    Task<Employee?> GetByApplicationUserIdAsync(
    string applicationUserId,
    CancellationToken cancellationToken = default);
    Task<List<Employee>> GetActiveEmployeesAsync(
    CancellationToken cancellationToken = default);
    Task<int> GetTotalEmployeesAsync(
    CancellationToken cancellationToken = default);

    Task<int> GetActiveEmployeesCountAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetInactiveEmployeesCountAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetManagersCountAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetMaleEmployeesCountAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetFemaleEmployeesCountAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetNewEmployeesThisMonthCountAsync(
        CancellationToken cancellationToken = default);
    Task<List<Employee>> GetRecentlyJoinedEmployeesAsync(
    int count,
    CancellationToken cancellationToken = default);

    Task<List<Employee>> GetLateEmployeesTodayAsync(
        CancellationToken cancellationToken = default);
    Task<Employee?> GetEmployeeDashboardAsync(
    int employeeId,
    CancellationToken cancellationToken = default);
    Task<(List<Employee> Employees, int TotalCount)> GetPagedAsync(
     int pageNumber,
     int pageSize,
     string? search,
     string? sortBy,
     string? sortDirection,
     CancellationToken cancellationToken = default);
}