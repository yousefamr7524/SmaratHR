using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeSalaries.Commands.ChangeEmployeeSalary;

public sealed record ChangeEmployeeSalaryCommand(
    int EmployeeId,
    int SalaryStructureId,
    DateOnly EffectiveFrom)
    : IRequest<Result>;