using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Payrolls.Commands.DeletePayroll;

public class DeletePayrollCommandHandler
    : IRequestHandler<DeletePayrollCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePayrollCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeletePayrollCommand request,
        CancellationToken cancellationToken)
    {
        var payroll = await _unitOfWork.Payrolls
            .GetByIdAsync(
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
                PayrollErrors.CannotDeletePayroll);
        }

        _unitOfWork.Payrolls.Delete(payroll);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}