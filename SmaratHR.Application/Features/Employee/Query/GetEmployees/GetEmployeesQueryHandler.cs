using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Models;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Employees.DTOs;

namespace SmaratHR.Application.Features.Employees.Queries.GetEmployees;

public class GetEmployeesQueryHandler
    : IRequestHandler<GetEmployeesQuery, Result<PaginatedResponse<EmployeeDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeesQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedResponse<EmployeeDto>>> Handle(
        GetEmployeesQuery request,
        CancellationToken cancellationToken)
    {
        var (employees, totalCount) =
            await _unitOfWork.Employees.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.SortBy,
                request.SortDirection,
                cancellationToken);

        var employeeDtos = employees
            .Select(x => new EmployeeDto
            {
                Id = x.Id,
                EmployeeCode = x.EmployeeCode,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                MobileNumber = x.MobileNumber,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender?.ToString(),
                MaritalStatus = x.MaritalStatus?.ToString(),
                Nationality = x.Nationality,
                Address = x.Address,
                City = x.City,
                State = x.State,
                ZipCode = x.ZipCode,
                ProfilePhoto = x.ProfilePhoto,
                EmployeeType = x.EmployeeType.ToString(),
                JoiningDate = x.JoiningDate,
                OfficeLocation = x.OfficeLocation,

                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department.Name,

                PositionId = x.PositionId,
                PositionName = x.Position.Name,

                WorkShiftId = x.WorkShiftId,
                WorkShiftName = x.WorkShift.Name,

                ManagerId = x.ManagerId,
                ManagerName = x.Manager == null
                    ? null
                    : $"{x.Manager.FirstName} {x.Manager.LastName}",

                ApplicationUserId = x.ApplicationUserId,

                Status = x.Status.ToString()
            })
            .ToList();

        var response = new PaginatedResponse<EmployeeDto>
        {
            Success = true,
            Message = "Employees retrieved successfully.",

            Data = employeeDtos,

            PageNumber = request.PageNumber,

            PageSize = request.PageSize,

            TotalCount = totalCount,

            TotalPages = (int)Math.Ceiling(
                totalCount / (double)request.PageSize)
        };

        return Result.Success(response);
    }
}