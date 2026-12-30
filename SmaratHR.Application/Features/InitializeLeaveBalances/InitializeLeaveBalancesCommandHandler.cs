using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveBalances.Errors;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.InitializeLeaveBalances;

public class InitializeLeaveBalancesCommandHandler
    : IRequestHandler<InitializeLeaveBalancesCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public InitializeLeaveBalancesCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        InitializeLeaveBalancesCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(
            request.EmployeeId,
            cancellationToken);

        if (employee is null || employee.IsDeleted)
            return Result.Failure(
                LeaveBalanceErrors.EmployeeNotFound);

        var initialized = await _unitOfWork.LeaveBalances.ExistsAsync(
            request.EmployeeId,
            cancellationToken);

        if (initialized)
            return Result.Failure(
                LeaveBalanceErrors.AlreadyInitialized);

        var leaveTypes = await _unitOfWork.LeaveTypes.GetActiveAsync(
            cancellationToken);

        if (!leaveTypes.Any())
            return Result.Failure(
                LeaveBalanceErrors.LeaveTypesNotFound);

        var balances = leaveTypes.Select(x => new LeaveBalance
        {
            EmployeeId = employee.Id,
            LeaveTypeId = x.Id,
            TotalDays = x.DefaultDays,
            UsedDays = 0,
            RemainingDays = x.DefaultDays
        }).ToList();

        await _unitOfWork.LeaveBalances.AddRangeAsync(
            balances,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}