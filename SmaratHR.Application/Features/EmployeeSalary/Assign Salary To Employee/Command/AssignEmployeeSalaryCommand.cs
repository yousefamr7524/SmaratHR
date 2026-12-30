using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeSalaries.Commands.AssignEmployeeSalary;

public sealed record AssignEmployeeSalaryCommand(
    int EmployeeId,
    int SalaryStructureId,
    DateOnly EffectiveFrom)
    : IRequest<Result>;