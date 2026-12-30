using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Employees.DTOs;
using SmaratHR.Application.Features.Employees.Errors;

namespace SmaratHR.Application.Features.Employees.Queries.GetEmployeeById;

public class GetEmployeeByIdQueryHandler
    : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeeByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EmployeeDto>> Handle(
        GetEmployeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork
            .Employees
            .GetWithDetailsAsync(
                request.Id,
                cancellationToken);

        if (employee is null)
            return Result.Failure<EmployeeDto>(
                EmployeeErrors.NotFound);

        var dto = new EmployeeDto
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            MobileNumber = employee.MobileNumber,
            DateOfBirth = employee.DateOfBirth,
            Gender = employee.Gender?.ToString(),
            MaritalStatus = employee.MaritalStatus?.ToString(),
            Nationality = employee.Nationality,
            Address = employee.Address,
            City = employee.City,
            State = employee.State,
            ZipCode = employee.ZipCode,
            ProfilePhoto = employee.ProfilePhoto,
            EmployeeType = employee.EmployeeType.ToString(),
            JoiningDate = employee.JoiningDate,
            OfficeLocation = employee.OfficeLocation,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department.Name,

            PositionId = employee.PositionId,
            PositionName = employee.Position.Name,

            WorkShiftId = employee.WorkShiftId ,
            WorkShiftName = employee.WorkShift.Name,

            ManagerId = employee.ManagerId,
            ManagerName = employee.Manager == null
    ? null
    : $"{employee.Manager.FirstName} {employee.Manager.LastName}",

            ApplicationUserId = employee.ApplicationUserId,
            Status = employee.Status.ToString()
        };

        return Result.Success(dto);
    }
}