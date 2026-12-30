using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Employees.DTOs;

public class GetEmployeesQuery
    : IRequest<Result<PaginatedResponse<EmployeeDto>>>
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public string? Search { get; init; }

    public string? SortBy { get; init; } = "EmployeeCode";

    public string? SortDirection { get; init; } = "asc";
}