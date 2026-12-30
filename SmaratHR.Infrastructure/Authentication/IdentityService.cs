using Microsoft.AspNetCore.Identity;
using SmaratHR.Application.Common.Errors;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Models;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Authentication.CreateHR;
using SmaratHR.Application.Features.Authentication.GetHRById;
using SmaratHR.Application.Features.Authentication.GetHRs;
using SmaratHR.Application.Features.Authentication.Login;
using SmaratHR.Application.Features.EmployeeAccounts.Queries.GetEmployeeAccount;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;
    public IdentityService(
        UserManager<ApplicationUser> userManager,
        IJwtTokenGenerator jwtTokenGenerator,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LoginResponse>> LoginAsync(
        string email,
        string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result.Failure<LoginResponse>(
                new Error(
                    "Auth.InvalidCredentials",
                    "Invalid email or password."));
        }

        if (!user.IsActive)
        {
            return Result.Failure<LoginResponse>(
                new Error(
                    "Auth.InactiveAccount",
                    "Your account is inactive."));
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

        if (!isPasswordValid)
        {
            return Result.Failure<LoginResponse>(
                new Error(
                    "Auth.InvalidCredentials",
                    "Invalid email or password."));
        }

        var roles = await _userManager.GetRolesAsync(user);

        var jwtUser = new JwtUser
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            Roles = roles
        };

        var token = _jwtTokenGenerator.GenerateToken(jwtUser);

        var response = new LoginResponse
        {
            Token = token,
            User = new LoginUserDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                Roles = roles.ToList()
            }
        };

        return Result.Success(response);
    }
    public async Task<Result<CreateHRResponse>> CreateHRAsync(
    CreateHRCommand command)
    {
        var emailExists = await _userManager.FindByEmailAsync(command.Email);

        if (emailExists is not null)
        {
            return Result.Failure<CreateHRResponse>(
                new Error(
                    "Auth.EmailAlreadyExists",
                    "Email already exists."));
        }


        var userNameExists =
            await _userManager.FindByNameAsync(command.UserName);


        if (userNameExists is not null)
        {
            return Result.Failure<CreateHRResponse>(
                new Error(
                    "Auth.UserNameAlreadyExists",
                    "Username already exists."));
        }



        var user = new ApplicationUser
        {
            UserName = command.UserName.Trim(),

            Email = command.Email.Trim(),

            IsActive = true,

            EmailConfirmed = true
        };



        var result =
            await _userManager.CreateAsync(
                user,
                command.Password);



        if (!result.Succeeded)
        {
            return Result.Failure<CreateHRResponse>(
                new Error(
                    "Auth.CreateFailed",
                    string.Join(
                        ", ",
                        result.Errors.Select(x => x.Description))));
        }



        var roleResult =
            await _userManager.AddToRoleAsync(
                user,
                Roles.HR);



        if (!roleResult.Succeeded)
        {
            return Result.Failure<CreateHRResponse>(
                new Error(
                    "Auth.RoleAssignFailed",
                    string.Join(
                        ", ",
                        roleResult.Errors.Select(x => x.Description))));
        }



        var employee = new Employee
        {
            EmployeeCode =
                $"EMP-{Guid.NewGuid().ToString()[..8].ToUpper()}",


            FirstName = command.FirstName,

            LastName = command.LastName,


            Email = command.Email.Trim(),

            MobileNumber = command.MobileNumber,


            DepartmentId = command.DepartmentId,

            PositionId = command.PositionId,


            EmployeeType = EmployeeType.FullTime,


            JoiningDate = DateTime.UtcNow,


            Status = EmployeeStatus.Active,


            ApplicationUserId = user.Id
        };



        await _employeeRepository.AddAsync(employee);


        await _unitOfWork.SaveChangesAsync();



        return Result.Success(new CreateHRResponse
        {
            UserId = user.Id,

            UserName = user.UserName!,

            Email = user.Email!
        });
    }
    public async Task<Result<List<GetHRResponse>>> GetHRsAsync()
    {
        var users = await _userManager.GetUsersInRoleAsync(Roles.HR);

        var result = users
            .Select(x => new GetHRResponse
            {
                Id = x.Id,
                UserName = x.UserName!,
                Email = x.Email!,
                IsActive = x.IsActive
            })
            .ToList();

        return Result.Success(result);
    }
    public async Task<Result> DisableHRAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return Result.Failure(new Error(
                "Auth.UserNotFound",
                "HR user not found."));
        }

        if (!await _userManager.IsInRoleAsync(user, Roles.HR))
        {
            return Result.Failure(new Error(
                "Auth.InvalidRole",
                "User is not HR."));
        }

        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return Result.Failure(new Error(
                "Auth.DisableFailed",
                "Failed to disable HR account."));
        }

        return Result.Success();
    }
    public async Task<Result<bool>> EnableHRAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return Result.Failure<bool>(
                new Error(
                    "Auth.UserNotFound",
                    "HR user not found."));
        }

        if (!await _userManager.IsInRoleAsync(user, Roles.HR))
        {
            return Result.Failure<bool>(
                new Error(
                    "Auth.InvalidRole",
                    "User is not HR."));
        }

        user.IsActive = true;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return Result.Failure<bool>(
                new Error(
                    "Auth.EnableFailed",
                    "Failed to enable HR account."));
        }

        return Result.Success(true);
    }
    public async Task<Result<GetHRByIdResponse>> GetHRByIdAsync(
    string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return Result.Failure<GetHRByIdResponse>(
                new Error(
                    "Auth.UserNotFound",
                    "HR user not found."));
        }

        if (!await _userManager.IsInRoleAsync(user, Roles.HR))
        {
            return Result.Failure<GetHRByIdResponse>(
                new Error(
                    "Auth.InvalidRole",
                    "User is not HR."));
        }

        return Result.Success(new GetHRByIdResponse
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            IsActive = user.IsActive
        });
    }
    public async Task<Result<string>> CreateEmployeeAccountAsync(
    string firstName,
    string lastName,
    string email,
    string password)
    {
        var emailExists = await _userManager.FindByEmailAsync(email);

        if (emailExists is not null)
        {
            return Result.Failure<string>(
                new Error(
                    "Auth.EmailAlreadyExists",
                    "Email already exists."));
        }

        var userName = email.Split('@')[0];

        while (await _userManager.FindByNameAsync(userName) is not null)
        {
            userName += Random.Shared.Next(100, 999);
        }

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email.Trim(),
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return Result.Failure<string>(
                new Error(
                    "Auth.CreateFailed",
                    string.Join(", ", result.Errors.Select(x => x.Description))));
        }

        await _userManager.AddToRoleAsync(user, Roles.Employee);

        return Result.Success(user.Id);
    }
    public async Task<Result> UpdateEmployeeAccountAsync(
    string userId,
    string email)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return Result.Failure(
                new Error(
                    "Auth.UserNotFound",
                    "Employee account not found."));
        }

        var emailOwner = await _userManager.FindByEmailAsync(email);

        if (emailOwner is not null && emailOwner.Id != userId)
        {
            return Result.Failure(
                new Error(
                    "Auth.EmailAlreadyExists",
                    "Email already exists."));
        }

        user.Email = email.Trim();
        user.NormalizedEmail = email.ToUpper();

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return Result.Failure(
                new Error(
                    "Auth.UpdateFailed",
                    string.Join(", ", result.Errors.Select(x => x.Description))));
        }

        return Result.Success();
    }
    public async Task<Result<GetEmployeeAccountResponse>> GetEmployeeAccountAsync(
    string applicationUserId)
    {
        var user = await _userManager.FindByIdAsync(applicationUserId);

        if (user is null)
        {
            return Result.Failure<GetEmployeeAccountResponse>(
                new Error(
                    "Auth.UserNotFound",
                    "Employee account not found."));
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Result.Success(new GetEmployeeAccountResponse
        {
            ApplicationUserId = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? string.Empty,
            IsActive = user.IsActive,
            EmailConfirmed = user.EmailConfirmed
        });
    }
    public async Task<Result> DisableEmployeeAccountAsync(
    string applicationUserId)
    {
        var user = await _userManager.FindByIdAsync(applicationUserId);

        if (user is null)
        {
            return Result.Failure(
                new Error(
                    "Auth.UserNotFound",
                    "Employee account not found."));
        }

        if (!await _userManager.IsInRoleAsync(user, Roles.Employee))
        {
            return Result.Failure(
                new Error(
                    "Auth.InvalidRole",
                    "User is not an employee."));
        }

        if (!user.IsActive)
        {
            return Result.Success();
        }

        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return Result.Failure(
                new Error(
                    "Auth.DisableFailed",
                    string.Join(", ", result.Errors.Select(x => x.Description))));
        }

        return Result.Success();
    }
    public async Task<Result> EnableEmployeeAccountAsync(
    string applicationUserId)
    {
        var user = await _userManager.FindByIdAsync(applicationUserId);

        if (user is null)
        {
            return Result.Failure(
                new Error(
                    "Auth.UserNotFound",
                    "Employee account not found."));
        }

        if (!await _userManager.IsInRoleAsync(user, Roles.Employee))
        {
            return Result.Failure(
                new Error(
                    "Auth.InvalidRole",
                    "User is not an employee."));
        }

        if (user.IsActive)
        {
            return Result.Success();
        }

        user.IsActive = true;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return Result.Failure(
                new Error(
                    "Auth.EnableFailed",
                    string.Join(", ", result.Errors.Select(x => x.Description))));
        }

        return Result.Success();
    }
    public async Task<Result> ResetEmployeePasswordAsync(
    string applicationUserId,
    string newPassword)
    {
        var user = await _userManager.FindByIdAsync(applicationUserId);

        if (user is null)
        {
            return Result.Failure(
                new Error(
                    "Auth.UserNotFound",
                    "Employee account not found."));
        }

        var isSamePassword = await _userManager.CheckPasswordAsync(
            user,
            newPassword);

        if (isSamePassword)
        {
            return Result.Failure(
                new Error(
                    "Auth.SamePassword",
                    "The new password must be different from the current password."));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var result = await _userManager.ResetPasswordAsync(
            user,
            token,
            newPassword);

        if (!result.Succeeded)
        {
            return Result.Failure(
                new Error(
                    "Auth.ResetPasswordFailed",
                    string.Join(", ", result.Errors.Select(x => x.Description))));
        }

        return Result.Success();
    }
}