using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.EmployeeAccounts.Queries.GetEmployeeAccount;
using SmaratHR.Application.Features.Employees.Errors;

namespace SmaratHR.Application.Features.EmployeeAccounts.Queries.GetEmployeeAccount;

public class GetEmployeeAccountQueryHandler
    : IRequestHandler<GetEmployeeAccountQuery, Result<GetEmployeeAccountResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;

    public GetEmployeeAccountQueryHandler(
        IUnitOfWork unitOfWork,
        IIdentityService identityService)
    {
        _unitOfWork = unitOfWork;
        _identityService = identityService;
    }

    public async Task<Result<GetEmployeeAccountResponse>> Handle(
        GetEmployeeAccountQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(
            request.EmployeeId,
            cancellationToken);

        if (employee is null || employee.IsDeleted)
        {
            return Result.Failure<GetEmployeeAccountResponse>(
                EmployeeErrors.NotFound);
        }

        var result = await _identityService.GetEmployeeAccountAsync(
            employee.ApplicationUserId);

        if (result.IsFailure)
        {
            return Result.Failure<GetEmployeeAccountResponse>(
                result.Error);
        }

        result.Value.EmployeeId = employee.Id;

        return Result.Success(result.Value);
    }
}