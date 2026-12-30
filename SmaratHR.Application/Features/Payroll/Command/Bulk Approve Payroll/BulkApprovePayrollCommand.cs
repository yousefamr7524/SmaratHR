using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkApprovePayroll;

public sealed record BulkApprovePayrollCommand(
    int Year,
    int Month)
    : IRequest<Result<BulkApprovePayrollResponse>>;