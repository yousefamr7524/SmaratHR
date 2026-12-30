using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.EmployeeAccounts.Queries.GetEmployeeAccount;

public record GetEmployeeAccountQuery(
    int EmployeeId
) : IRequest<Result<GetEmployeeAccountResponse>>;