using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.EmployeeSalaries.Errors;

namespace SmaratHR.Application.Features.EmployeeSalaries.Queries.GetCurrentEmployeeSalary;

public class GetCurrentEmployeeSalaryQueryHandler
    : IRequestHandler<GetCurrentEmployeeSalaryQuery, Result<GetCurrentEmployeeSalaryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCurrentEmployeeSalaryQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetCurrentEmployeeSalaryResponse>> Handle(
        GetCurrentEmployeeSalaryQuery request,
        CancellationToken cancellationToken)
    {
        var salary = await _unitOfWork.EmployeeSalaries
            .GetCurrentSalaryAsync(
                request.EmployeeId,
                cancellationToken);

        if (salary is null)
        {
            return Result.Failure<GetCurrentEmployeeSalaryResponse>(
                EmployeeSalaryErrors.CurrentSalaryNotFound);
        }

        var response = new GetCurrentEmployeeSalaryResponse
        {
            EmployeeId = salary.EmployeeId,

            EmployeeName = salary.Employee.FirstName,

            SalaryStructureId = salary.SalaryStructureId,

            SalaryStructureName = salary.SalaryStructure.Name,

            BasicSalary = salary.BasicSalary,

            HousingAllowance = salary.HousingAllowance,

            TransportationAllowance = salary.TransportationAllowance,

            OtherAllowance = salary.OtherAllowance,

            InsuranceDeduction = salary.InsuranceDeduction,

            TaxDeduction = salary.TaxDeduction,

            EffectiveFrom = salary.EffectiveFrom
        };

        return Result.Success(response);
    }
}