public class EmployeeProfileDto
{
    public int EmployeeId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public string Position { get; set; } = string.Empty;

    public DateOnly JoiningDate { get; set; }

    public string EmploymentStatus { get; set; } = string.Empty;

    public string? ProfileImage { get; set; }
}