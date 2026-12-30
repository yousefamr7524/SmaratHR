using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeAccounts.Commands.ResetEmployeePassword;

public record ResetEmployeePasswordCommand(
    int EmployeeId,
    string NewPassword,
    string ConfirmPassword
) : IRequest<Result>;