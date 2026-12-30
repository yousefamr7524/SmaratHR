using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Employees.Errors;
using SmaratHR.Application.Features.WorkShifts.Errors;

namespace SmaratHR.Application.Features.Employee.Command.Update;

public class UpdateEmployeeCommandHandler
    : IRequestHandler<UpdateEmployeeCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;
    private readonly IFileStorageService _fileStorageService;

    public UpdateEmployeeCommandHandler(
        IUnitOfWork unitOfWork,
        IIdentityService identityService,
        IFileStorageService fileStorageService)
    {
        _unitOfWork = unitOfWork;
        _identityService = identityService;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result> Handle(
        UpdateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
       

        var employee = await _unitOfWork.Employees.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (employee is null || employee.IsDeleted)
        {
            return Result.Failure(
                EmployeeErrors.NotFound);
        }

       

        var codeExists =
            await _unitOfWork.Employees.GetByEmployeeCodeAsync(
                request.EmployeeCode,
                cancellationToken);

        if (codeExists is not null &&
            codeExists.Id != request.Id)
        {
            return Result.Failure(
                EmployeeErrors.EmployeeCodeAlreadyExists);
        }

       

        var emailExists =
            await _unitOfWork.Employees.GetByEmailAsync(
                request.Email,
                cancellationToken);

        if (emailExists is not null &&
            emailExists.Id != request.Id)
        {
            return Result.Failure(
                EmployeeErrors.EmailAlreadyExists);
        }

        

        var department =
            await _unitOfWork.Departments.GetByIdAsync(
                request.DepartmentId,
                cancellationToken);

        if (department is null || !department.IsActive)
        {
            return Result.Failure(
                EmployeeErrors.DepartmentNotFound);
        }

        

        var position =
            await _unitOfWork.Positions.GetByIdAsync(
                request.PositionId,
                cancellationToken);

        if (position is null || !position.IsActive)
        {
            return Result.Failure(
                EmployeeErrors.PositionNotFound);
        }

       

        var workShift =
            await _unitOfWork.WorkShifts.GetByIdAsync(
                request.WorkShiftId,
                cancellationToken);

        if (workShift is null || !workShift.IsActive)
        {
            return Result.Failure(
                WorkShiftErrors.WorkShiftNotFound);
        }

       

        if (request.ManagerId.HasValue)
        {
            if (request.ManagerId.Value == request.Id)
            {
                return Result.Failure(
                    EmployeeErrors.ManagerNotFound);
            }

            var manager =
                await _unitOfWork.Employees.GetByIdAsync(
                    request.ManagerId.Value,
                    cancellationToken);

            if (manager is null || manager.IsDeleted)
            {
                return Result.Failure(
                    EmployeeErrors.ManagerNotFound);
            }
        }

     

        var identityResult =
            await _identityService.UpdateEmployeeAccountAsync(
                employee.ApplicationUserId,
                request.Email.Trim());

        if (identityResult.IsFailure)
        {
            return Result.Failure(
                identityResult.Error);
        }

       

        string? oldProfilePhoto = employee.ProfilePhoto;

        if (request.ProfilePhoto is not null)
        {
            var newProfilePhoto =
                await _fileStorageService.UploadAsync(
                    request.ProfilePhoto,
                    "employees",
                    cancellationToken);

            employee.ProfilePhoto = newProfilePhoto;
        }

     

        employee.EmployeeCode =
            request.EmployeeCode.Trim();

        employee.FirstName =
            request.FirstName.Trim();

        employee.LastName =
            request.LastName.Trim();

        employee.Email =
            request.Email.Trim();

        employee.MobileNumber =
            request.MobileNumber.Trim();

        employee.DateOfBirth =
            request.DateOfBirth;

        employee.Gender =
            request.Gender;

        employee.MaritalStatus =
            request.MaritalStatus;

        employee.Nationality =
            request.Nationality?.Trim();

        employee.Address =
            request.Address?.Trim();

        employee.City =
            request.City?.Trim();

        employee.State =
            request.State?.Trim();

        employee.ZipCode =
            request.ZipCode?.Trim();

        employee.EmployeeType =
            request.EmployeeType;

        employee.JoiningDate =
            request.JoiningDate;

        employee.OfficeLocation =
            request.OfficeLocation?.Trim();

        employee.DepartmentId =
            request.DepartmentId;

        employee.PositionId =
            request.PositionId;

        employee.WorkShiftId =
            request.WorkShiftId;

        employee.ManagerId =
            request.ManagerId;

        employee.Status =
            request.Status;

    

        _unitOfWork.Employees.Update(employee);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

       
        if (request.ProfilePhoto is not null &&
            !string.IsNullOrWhiteSpace(oldProfilePhoto))
        {
            await _fileStorageService.DeleteAsync(
                oldProfilePhoto);
        }

        return Result.Success();
    }
}