using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.CreateSalaryStructure;

public sealed record CreateSalaryStructureCommand(
    string Name,
    decimal BasicSalary,
    decimal HousingAllowance,
    decimal TransportationAllowance,
    decimal OtherAllowance,
    decimal InsuranceDeduction,
    decimal TaxDeduction,
    decimal OvertimeRatePerMinute,
    decimal LateDeductionPerMinute,
    decimal LeaveDeductionPerDay)
    : IRequest<Result>;