
using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Departments.Errors;
using SmaratHR.Domain.Entity;

namespace SmaratHR.Application.Features.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommandHandler
    : IRequestHandler<CreateDepartmentCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateDepartmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        CreateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        // Validate department name before using Trim()
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<int>(
                DepartmentErrors.NameRequired);
        }

        var departmentName = request.Name.Trim();

        // Check duplicate department name
        var exists = await _unitOfWork.Departments.AnyAsync(
            d => d.Name == departmentName,
            cancellationToken);

        if (exists)
        {
            return Result.Failure<int>(
                DepartmentErrors.AlreadyExists);
        }

        var department = new Department
        {
            Name = departmentName,
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            IsActive = true
        };

        await _unitOfWork.Departments.AddAsync(
            department,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success(department.Id);
    }
}

