using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkPayPayroll;

public sealed record BulkPayPayrollCommand(
    int Year,
    int Month)
    : IRequest<Result<BulkPayPayrollResponse>>;