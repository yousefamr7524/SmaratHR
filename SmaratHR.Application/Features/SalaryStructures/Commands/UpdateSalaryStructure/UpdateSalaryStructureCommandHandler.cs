using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.SalaryStructures.Errors;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.UpdateSalaryStructure;

public class UpdateSalaryStructureCommandHandler
    : IRequestHandler<UpdateSalaryStructureCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSalaryStructureCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateSalaryStructureCommand request,
        CancellationToken cancellationToken)
    {
        var salaryStructure = await _unitOfWork.SalaryStructures
            .GetByIdAsync(
                request.Id,
                cancellationToken);

        if (salaryStructure is null)
        {
            return Result.Failure(
                SalaryStructureErrors.NotFound);
        }

        var exists = await _unitOfWork.SalaryStructures
            .ExistsByNameAsync(
                request.Name,
                request.Id,
                cancellationToken);

        if (exists)
        {
            return Result.Failure(
                SalaryStructureErrors.AlreadyExists);
        }

        salaryStructure.Name = request.Name.Trim();

        salaryStructure.BasicSalary = request.BasicSalary;

        salaryStructure.HousingAllowance = request.HousingAllowance;

        salaryStructure.TransportationAllowance = request.TransportationAllowance;

        salaryStructure.OtherAllowance = request.OtherAllowance;

        salaryStructure.InsuranceDeduction = request.InsuranceDeduction;

        salaryStructure.TaxDeduction = request.TaxDeduction;

        salaryStructure.OvertimeRatePerMinute = request.OvertimeRatePerMinute;

        salaryStructure.LateDeductionPerMinute = request.LateDeductionPerMinute;

        salaryStructure.LeaveDeductionPerDay = request.LeaveDeductionPerDay;

        _unitOfWork.SalaryStructures.Update(salaryStructure);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}