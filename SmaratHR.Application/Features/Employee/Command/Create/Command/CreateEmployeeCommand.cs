
using MediatR;
using Microsoft.AspNetCore.Http;
using SmaratHR.Application.Common.Results;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Employee.Command.Create.Command;

public record CreateEmployeeCommand(
    string EmployeeCode,
    string FirstName,
    string LastName,
    string Email,
    string MobileNumber,
    DateTime? DateOfBirth,
    Gender? Gender,
    MaritalStatus? MaritalStatus,
    string? Nationality,
    string? Address,
    string? City,
    string? State,
    string? ZipCode,
    IFormFile? ProfilePhoto,
    EmployeeType EmployeeType,
    DateTime JoiningDate,
    string? OfficeLocation,
    int DepartmentId,
    int PositionId,
    int WorkShiftId,
    int? ManagerId,
    string Password,
    string ConfirmPassword
) : IRequest<Result<int>>;
