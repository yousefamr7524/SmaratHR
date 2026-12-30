using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Authentication.CreateHR;
using SmaratHR.Application.Features.Authentication.GetHRById;
using SmaratHR.Application.Features.Authentication.GetHRs;
using SmaratHR.Application.Features.Authentication.Login;
using SmaratHR.Application.Features.EmployeeAccounts.Queries.GetEmployeeAccount;

public interface IIdentityService
{
    Task<Result<LoginResponse>> LoginAsync(
        string email,
        string password);

    Task<Result<CreateHRResponse>> CreateHRAsync(
        CreateHRCommand command);
    Task<Result<List<GetHRResponse>>> GetHRsAsync();
    Task<Result> DisableHRAsync(string userId);
    Task<Result<bool>> EnableHRAsync(string userId);
    Task<Result<GetHRByIdResponse>> GetHRByIdAsync(string userId);
    Task<Result<string>> CreateEmployeeAccountAsync(
    string firstName,
    string lastName,
    string email,
    string password);
    Task<Result> UpdateEmployeeAccountAsync(
    string userId,
    string email);
    Task<Result<GetEmployeeAccountResponse>> GetEmployeeAccountAsync(
    string applicationUserId);
    Task<Result> DisableEmployeeAccountAsync(
    string applicationUserId);
    Task<Result> EnableEmployeeAccountAsync(
    string applicationUserId);
    Task<Result> ResetEmployeePasswordAsync(
    string applicationUserId,
    string newPassword);
}