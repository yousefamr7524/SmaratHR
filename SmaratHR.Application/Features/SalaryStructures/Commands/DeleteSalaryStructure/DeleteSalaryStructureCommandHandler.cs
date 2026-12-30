using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.SalaryStructures.Errors;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.DeleteSalaryStructure;

public class DeleteSalaryStructureCommandHandler
    : IRequestHandler<DeleteSalaryStructureCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSalaryStructureCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteSalaryStructureCommand request,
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

        var hasEmployees = await _unitOfWork.SalaryStructures
            .HasEmployeesAsync(
                request.Id,
                cancellationToken);

        if (hasEmployees)
        {
            return Result.Failure(
                SalaryStructureErrors.CannotDelete);
        }

        salaryStructure.IsActive = false;

        _unitOfWork.SalaryStructures.Update(
            salaryStructure);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}