using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Employees.Errors;

namespace SmaratHR.Application.Features.EmployeeAccounts.Commands.EnableEmployeeAccount;

public class EnableEmployeeAccountCommandHandler
    : IRequestHandler<EnableEmployeeAccountCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;

    public EnableEmployeeAccountCommandHandler(
        IUnitOfWork unitOfWork,
        IIdentityService identityService)
    {
        _unitOfWork = unitOfWork;
        _identityService = identityService;
    }

    public async Task<Result> Handle(
        EnableEmployeeAccountCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(
            request.EmployeeId,
            cancellationToken);

        if (employee is null || employee.IsDeleted)
        {
            return Result.Failure(EmployeeErrors.NotFound);
        }

        var result = await _identityService.EnableEmployeeAccountAsync(
            employee.ApplicationUserId);

        if (result.IsFailure)
        {
            return Result.Failure(result.Error);
        }

        return Result.Success();
    }
}