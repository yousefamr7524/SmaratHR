using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeSalaries.Queries.GetEmployeeSalaryHistory;

public sealed record GetEmployeeSalaryHistoryQuery(
    int EmployeeId)
    : IRequest<Result<List<GetEmployeeSalaryHistoryResponse>>>;