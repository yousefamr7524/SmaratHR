using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.EmployeeSalaries.Errors;

namespace SmaratHR.Application.Features.EmployeeSalaries.Queries.GetEmployeeSalaryHistory;

public class GetEmployeeSalaryHistoryQueryHandler
    : IRequestHandler<GetEmployeeSalaryHistoryQuery,
        Result<List<GetEmployeeSalaryHistoryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeeSalaryHistoryQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetEmployeeSalaryHistoryResponse>>> Handle(
        GetEmployeeSalaryHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees
            .GetByIdAsync(
                request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            return Result.Failure<List<GetEmployeeSalaryHistoryResponse>>(
                EmployeeSalaryErrors.EmployeeNotFound);
        }

        var salaries = await _unitOfWork.EmployeeSalaries
            .GetSalaryHistoryAsync(
                request.EmployeeId,
                cancellationToken);

        var response = salaries
            .Select(x => new GetEmployeeSalaryHistoryResponse
            {
                Id = x.Id,

                SalaryStructureId = x.SalaryStructureId,

                SalaryStructureName = x.SalaryStructure.Name,

                BasicSalary = x.BasicSalary,

                HousingAllowance = x.HousingAllowance,

                TransportationAllowance = x.TransportationAllowance,

                OtherAllowance = x.OtherAllowance,

                InsuranceDeduction = x.InsuranceDeduction,

                TaxDeduction = x.TaxDeduction,

                EffectiveFrom = x.EffectiveFrom,

                EffectiveTo = x.EffectiveTo,

                IsActive = x.IsActive
            })
            .ToList();

        return Result.Success(response);
    }
}