using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkPayPayroll;

public class BulkPayPayrollCommandHandler
    : IRequestHandler<
        BulkPayPayrollCommand,
        Result<BulkPayPayrollResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public BulkPayPayrollCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<BulkPayPayrollResponse>> Handle(
        BulkPayPayrollCommand request,
        CancellationToken cancellationToken)
    {
        var payrolls =
            await _unitOfWork.Payrolls
                .GetApprovedPayrollsAsync(
                    request.Year,
                    request.Month,
                    cancellationToken);

        int paid = 0;
        int skipped = 0;

        foreach (var payroll in payrolls)
        {
            if (payroll.Status != PayrollStatus.Approved)
            {
                skipped++;
                continue;
            }

            payroll.Status = PayrollStatus.Paid;
            payroll.PaidAt = DateTime.UtcNow;

            paid++;
        }

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success(
            new BulkPayPayrollResponse
            {
                Paid = paid,
                Skipped = skipped
            });
    }
}