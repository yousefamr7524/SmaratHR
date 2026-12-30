using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.SalaryStructures.Queries.GetSalaryStructures;

public class GetSalaryStructuresQueryHandler
    : IRequestHandler<GetSalaryStructuresQuery, Result<List<GetSalaryStructuresResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSalaryStructuresQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetSalaryStructuresResponse>>> Handle(
        GetSalaryStructuresQuery request,
        CancellationToken cancellationToken)
    {
        var salaryStructures = await _unitOfWork.SalaryStructures
            .GetActiveAsync(cancellationToken);

        var response = salaryStructures
            .Select(x => new GetSalaryStructuresResponse
            {
                Id = x.Id,
                Name = x.Name,

                BasicSalary = x.BasicSalary,
                HousingAllowance = x.HousingAllowance,
                TransportationAllowance = x.TransportationAllowance,
                OtherAllowance = x.OtherAllowance,

                InsuranceDeduction = x.InsuranceDeduction,
                TaxDeduction = x.TaxDeduction,

                OvertimeRatePerMinute = x.OvertimeRatePerMinute,
                LateDeductionPerMinute = x.LateDeductionPerMinute,
                LeaveDeductionPerDay = x.LeaveDeductionPerDay,

                IsActive = x.IsActive
            })
            .ToList();

        return Result.Success(response);
    }
}