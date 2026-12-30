namespace SmaratHR.Application.Features.EmployeeAccounts.Queries.GetEmployeeAccount;

public class GetEmployeeAccountResponse
{
    public int EmployeeId { get; set; }

    public string ApplicationUserId { get; set; } = default!;

    public string UserName { get; set; } = default!;

    public string Email { get; set; } = default!;

    public string Role { get; set; } = default!;

    public bool IsActive { get; set; }

    public bool EmailConfirmed { get; set; }
}