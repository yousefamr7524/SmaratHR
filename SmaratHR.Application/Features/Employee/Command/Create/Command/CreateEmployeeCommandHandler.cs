using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Employee.Command.Create.Command;
using SmaratHR.Application.Features.Employees.Errors;
using SmaratHR.Application.Features.WorkShifts.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Employee.Command.Create.Command;

public class CreateEmployeeCommandHandler
    : IRequestHandler<CreateEmployeeCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;
    private readonly IFileStorageService _fileStorageService;

    public CreateEmployeeCommandHandler(
        IUnitOfWork unitOfWork,
        IIdentityService identityService,
        IFileStorageService fileStorageService)
    {
        _unitOfWork = unitOfWork;
        _identityService = identityService;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result<int>> Handle(
        CreateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
    

        if (await _unitOfWork.Employees.GetByEmployeeCodeAsync(
                request.EmployeeCode,
                cancellationToken) is not null)
        {
            return Result.Failure<int>(
                EmployeeErrors.EmployeeCodeAlreadyExists);
        }

      

        if (await _unitOfWork.Employees.GetByEmailAsync(
                request.Email,
                cancellationToken) is not null)
        {
            return Result.Failure<int>(
                EmployeeErrors.EmailAlreadyExists);
        }

 

        var department = await _unitOfWork.Departments.GetByIdAsync(
            request.DepartmentId,
            cancellationToken);

        if (department is null || !department.IsActive)
        {
            return Result.Failure<int>(
                EmployeeErrors.DepartmentNotFound);
        }

   

        var position = await _unitOfWork.Positions.GetByIdAsync(
            request.PositionId,
            cancellationToken);

        if (position is null || !position.IsActive)
        {
            return Result.Failure<int>(
                EmployeeErrors.PositionNotFound);
        }



        var workShift = await _unitOfWork.WorkShifts.GetByIdAsync(
            request.WorkShiftId,
            cancellationToken);

        if (workShift is null || !workShift.IsActive)
        {
            return Result.Failure<int>(
                WorkShiftErrors.WorkShiftNotFound);
        }

        if (request.ManagerId.HasValue)
        {
            var manager = await _unitOfWork.Employees.GetByIdAsync(
                request.ManagerId.Value,
                cancellationToken);

            if (manager is null || manager.IsDeleted)
            {
                return Result.Failure<int>(
                    EmployeeErrors.ManagerNotFound);
            }
        }


        var identityResult =
            await _identityService.CreateEmployeeAccountAsync(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Password);

        if (identityResult.IsFailure)
        {
            return Result.Failure<int>(
                identityResult.Error);
        }

       

        string? profilePhotoPath = null;

        if (request.ProfilePhoto is not null)
        {
            profilePhotoPath =
                await _fileStorageService.UploadAsync(
                    request.ProfilePhoto,
                    "employees",
                    cancellationToken);
        }


        var employee = new Domain.Entities.Employee
        {
            EmployeeCode = request.EmployeeCode.Trim(),

            FirstName = request.FirstName.Trim(),

            LastName = request.LastName.Trim(),

            Email = request.Email.Trim(),

            MobileNumber = request.MobileNumber.Trim(),

            DateOfBirth = request.DateOfBirth,

            Gender = request.Gender,

            MaritalStatus = request.MaritalStatus,

            Nationality = request.Nationality?.Trim(),

            Address = request.Address?.Trim(),

            City = request.City?.Trim(),

            State = request.State?.Trim(),

            ZipCode = request.ZipCode?.Trim(),

            ProfilePhoto = profilePhotoPath,

            EmployeeType = request.EmployeeType,

            JoiningDate = request.JoiningDate,

            OfficeLocation = request.OfficeLocation?.Trim(),

            DepartmentId = request.DepartmentId,

            PositionId = request.PositionId,

            WorkShiftId = request.WorkShiftId,

            ManagerId = request.ManagerId,

            ApplicationUserId = identityResult.Value,

            Status = EmployeeStatus.Active,

            IsDeleted = false
        };

      

        await _unitOfWork.Employees.AddAsync(
            employee,
            cancellationToken);

   

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        

        return Result.Success(employee.Id);
    }
}

