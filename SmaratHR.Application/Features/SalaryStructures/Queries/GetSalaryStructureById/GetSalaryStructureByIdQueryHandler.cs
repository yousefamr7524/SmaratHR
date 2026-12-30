using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.SalaryStructures.Errors;

namespace SmaratHR.Application.Features.SalaryStructures.Queries.GetSalaryStructureById;

public class GetSalaryStructureByIdQueryHandler
    : IRequestHandler<GetSalaryStructureByIdQuery, Result<GetSalaryStructureByIdResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSalaryStructureByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetSalaryStructureByIdResponse>> Handle(
        GetSalaryStructureByIdQuery request,
        CancellationToken cancellationToken)
    {
        var salaryStructure = await _unitOfWork.SalaryStructures
            .GetActiveByIdAsync(
                request.Id,
                cancellationToken);

        if (salaryStructure is null)
        {
            return Result.Failure<GetSalaryStructureByIdResponse>(
                SalaryStructureErrors.NotFound);
        }

        var response = new GetSalaryStructureByIdResponse
        {
            Id = salaryStructure.Id,

            Name = salaryStructure.Name,

            BasicSalary = salaryStructure.BasicSalary,

            HousingAllowance = salaryStructure.HousingAllowance,

            TransportationAllowance = salaryStructure.TransportationAllowance,

            OtherAllowance = salaryStructure.OtherAllowance,

            InsuranceDeduction = salaryStructure.InsuranceDeduction,

            TaxDeduction = salaryStructure.TaxDeduction,

            OvertimeRatePerMinute = salaryStructure.OvertimeRatePerMinute,

            LateDeductionPerMinute = salaryStructure.LateDeductionPerMinute,

            LeaveDeductionPerDay = salaryStructure.LeaveDeductionPerDay,

            IsActive = salaryStructure.IsActive
        };

        return Result.Success(response);
    }
}