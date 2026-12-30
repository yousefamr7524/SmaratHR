namespace SmaratHR.Application.Features.Employees.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public string Email { get; set; } = string.Empty;

    public string MobileNumber { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? MaritalStatus { get; set; }

    public string? Nationality { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? ZipCode { get; set; }

    public string? ProfilePhoto { get; set; }

    public string EmployeeType { get; set; } = string.Empty;

    public DateTime JoiningDate { get; set; }

    public string? OfficeLocation { get; set; }

    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = string.Empty;

    public int PositionId { get; set; }

    public string PositionName { get; set; } = string.Empty;

    public int? ManagerId { get; set; }

    public string? ManagerName { get; set; }

    public string ApplicationUserId { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
    public int WorkShiftId { get; set; }

    public string? WorkShiftName { get; set; }
}