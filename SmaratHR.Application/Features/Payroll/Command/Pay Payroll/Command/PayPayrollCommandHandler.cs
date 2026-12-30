using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Payrolls.Commands.PayPayroll;

public class PayPayrollCommandHandler
    : IRequestHandler<PayPayrollCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public PayPayrollCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        PayPayrollCommand request,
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

        if (payroll.Status != PayrollStatus.Approved)
        {
            return Result.Failure(
                PayrollErrors.InvalidPayrollStatus);
        }

        payroll.Status = PayrollStatus.Paid;
        payroll.PaidAt = DateTime.UtcNow;

        _unitOfWork.Payrolls.Update(payroll);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}