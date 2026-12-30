using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.EmployeeSalaries.Errors;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Features.EmployeeSalaries.Commands.AssignEmployeeSalary;

public class AssignEmployeeSalaryCommandHandler
    : IRequestHandler<AssignEmployeeSalaryCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public AssignEmployeeSalaryCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        AssignEmployeeSalaryCommand request,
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

        var hasActiveSalary = await _unitOfWork.EmployeeSalaries
            .HasActiveSalaryAsync(
                request.EmployeeId,
                cancellationToken);

        if (hasActiveSalary)
        {
            return Result.Failure(
                EmployeeSalaryErrors.ActiveSalaryAlreadyExists);
        }

        var employeeSalary = new EmployeeSalary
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
                employeeSalary,
                cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}