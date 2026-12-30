using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.UpdateSalaryStructure;

public sealed record UpdateSalaryStructureCommand(
    int Id,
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