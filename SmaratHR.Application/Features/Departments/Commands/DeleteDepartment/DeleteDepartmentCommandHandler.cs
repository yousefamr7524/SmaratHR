using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Departments.Errors;

namespace SmaratHR.Application.Features.Departments.Commands.DeleteDepartment;

public class DeleteDepartmentCommandHandler
    : IRequestHandler<DeleteDepartmentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDepartmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (department is null)
            return Result.Failure(DepartmentErrors.NotFound);

        var hasEmployees = await _unitOfWork.Employees.AnyAsync(
            x => x.DepartmentId == request.Id &&
                 !x.IsDeleted,
            cancellationToken);

        if (hasEmployees)
            return Result.Failure(DepartmentErrors.HasEmployees);

        department.IsActive = false;

        _unitOfWork.Departments.Update(department);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}