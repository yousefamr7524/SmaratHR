using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeAccounts.Commands.EnableEmployeeAccount;

public record EnableEmployeeAccountCommand(
    int EmployeeId
) : IRequest<Result>;