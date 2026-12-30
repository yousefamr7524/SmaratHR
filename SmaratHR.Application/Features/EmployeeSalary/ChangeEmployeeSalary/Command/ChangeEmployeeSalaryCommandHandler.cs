using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.EmployeeSalaries.Errors;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Features.EmployeeSalaries.Commands.ChangeEmployeeSalary;

public class ChangeEmployeeSalaryCommandHandler
    : IRequestHandler<ChangeEmployeeSalaryCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public ChangeEmployeeSalaryCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        ChangeEmployeeSalaryCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees
            .GetByIdAsync(
                request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            return Result.Failure(
                EmployeeSalaryErrors.EmployeeNotFound);
        }

        var salaryStructure = await _unitOfWork.SalaryStructures
            .GetActiveByIdAsync(
                request.SalaryStructureId,
                cancellationToken);

        if (salaryStructure is null)
        {
            return Result.Failure(
                EmployeeSalaryErrors.SalaryStructureNotFound);
        }

        var currentSalary = await _unitOfWork.EmployeeSalaries
            .GetCurrentSalaryAsync(
                request.EmployeeId,
                cancellationToken);

        if (currentSalary is null)
        {
            return Result.Failure(
                EmployeeSalaryErrors.CurrentSalaryNotFound);
        }

        currentSalary.IsActive = false;
        currentSalary.EffectiveTo = request.EffectiveFrom.AddDays(-1);

        _unitOfWork.EmployeeSalaries.Update(currentSalary);

        var newSalary = new EmployeeSalary
        {
            EmployeeId = request.EmployeeId,

            SalaryStructureId = salaryStructure.Id,

            BasicSalary = salaryStructure.BasicSalary,

            HousingAllowance = salaryStructure.HousingAllowance,

            TransportationAllowance = salaryStructure.TransportationAllowance,

            OtherAllowance = salaryStructure.OtherAllowance,

            InsuranceDeduction = salaryStructure.InsuranceDeduction,

            TaxDeduction = salaryStructure.TaxDeduction,

            EffectiveFrom = request.EffectiveFrom,

            IsActive = true
        };

        await _unitOfWork.EmployeeSalaries
            .AddAsync(
                newSalary,
                cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}