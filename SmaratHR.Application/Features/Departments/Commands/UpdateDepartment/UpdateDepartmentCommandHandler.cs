using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Departments.Errors;

namespace SmaratHR.Application.Features.Departments.Commands.UpdateDepartment;

public class UpdateDepartmentCommandHandler
    : IRequestHandler<UpdateDepartmentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDepartmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (department is null)
            return Result.Failure(DepartmentErrors.NotFound);

        // Validate Name before calling Trim()
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure(DepartmentErrors.NameRequired);
        }

        var departmentName = request.Name.Trim();

        // Check duplicate name
        var exists = await _unitOfWork.Departments.AnyAsync(
            x => x.Name == departmentName &&
                 x.Id != request.Id,
            cancellationToken);

        if (exists)
        {
            return Result.Failure(
                DepartmentErrors.AlreadyExists);
        }

        department.Name = departmentName;

        department.Description =
            string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();

        _unitOfWork.Departments.Update(department);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}

