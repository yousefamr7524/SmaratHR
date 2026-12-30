using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Employees.DTOs;

namespace SmaratHR.Application.Features.Employees.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(int Id)
    : IRequest<Result<EmployeeDto>>;