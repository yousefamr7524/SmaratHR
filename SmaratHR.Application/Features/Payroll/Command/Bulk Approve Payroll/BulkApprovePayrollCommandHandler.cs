using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkApprovePayroll;

public class BulkApprovePayrollCommandHandler
    : IRequestHandler<BulkApprovePayrollCommand,
        Result<BulkApprovePayrollResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public BulkApprovePayrollCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<BulkApprovePayrollResponse>> Handle(
        BulkApprovePayrollCommand request,
        CancellationToken cancellationToken)
    {
        var payrolls =
            await _unitOfWork.Payrolls
                .GetDraftPayrollsAsync(
                    request.Year,
                    request.Month,
                    cancellationToken);

        int approved = 0;
        int skipped = 0;

        foreach (var payroll in payrolls)
        {
            if (payroll.Status != PayrollStatus.Draft)
            {
                skipped++;
                continue;
            }

            payroll.Status = PayrollStatus.Approved;
            payroll.ApprovedAt = DateTime.UtcNow;

            approved++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(
            new BulkApprovePayrollResponse
            {
                Approved = approved,
                Skipped = skipped
            });
    }
}