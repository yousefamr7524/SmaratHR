using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.SalaryStructures.Errors;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.CreateSalaryStructure;

public class CreateSalaryStructureCommandHandler
    : IRequestHandler<CreateSalaryStructureCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateSalaryStructureCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        CreateSalaryStructureCommand request,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.SalaryStructures
            .ExistsByNameAsync(
                request.Name,
                cancellationToken);

        if (exists)
        {
            return Result.Failure(
                SalaryStructureErrors.AlreadyExists);
        }

        var salaryStructure = new SalaryStructure
        {
            Name = request.Name.Trim(),

            BasicSalary = request.BasicSalary,

            HousingAllowance = request.HousingAllowance,

            TransportationAllowance = request.TransportationAllowance,

            OtherAllowance = request.OtherAllowance,

            InsuranceDeduction = request.InsuranceDeduction,

            TaxDeduction = request.TaxDeduction,

            OvertimeRatePerMinute = request.OvertimeRatePerMinute,

            LateDeductionPerMinute = request.LateDeductionPerMinute,

            LeaveDeductionPerDay = request.LeaveDeductionPerDay,

            IsActive = true
        };

        await _unitOfWork.SalaryStructures.AddAsync(
            salaryStructure,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}