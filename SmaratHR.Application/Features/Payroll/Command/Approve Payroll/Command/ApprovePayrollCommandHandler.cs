using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Payrolls.Commands.ApprovePayroll;

public class ApprovePayrollCommandHandler
    : IRequestHandler<ApprovePayrollCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public ApprovePayrollCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        ApprovePayrollCommand request,
        CancellationToken cancellationToken)
    {
        var payroll = await _unitOfWork.Payrolls.GetByIdAsync(
            request.PayrollId,
            cancellationToken);

        if (payroll is null)
        {
            return Result.Failure(
                PayrollErrors.NotFound);
        }

        if (payroll.Status != PayrollStatus.Draft)
        {
            return Result.Failure(
                PayrollErrors.InvalidPayrollStatus);
        }

        payroll.Status = PayrollStatus.Approved;
        payroll.ApprovedAt = DateTime.UtcNow;

        _unitOfWork.Payrolls.Update(payroll);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}