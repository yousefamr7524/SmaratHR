using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeAccounts.Commands.DisableEmployeeAccount;

public record DisableEmployeeAccountCommand(
    int EmployeeId
) : IRequest<Result>;