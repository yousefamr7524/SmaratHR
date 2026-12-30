using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeSalaries.Queries.GetCurrentEmployeeSalary;

public sealed record GetCurrentEmployeeSalaryQuery(
    int EmployeeId)
    : IRequest<Result<GetCurrentEmployeeSalaryResponse>>;