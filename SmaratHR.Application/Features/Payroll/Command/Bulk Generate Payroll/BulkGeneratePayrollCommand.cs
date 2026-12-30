using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkGeneratePayroll;

public sealed record BulkGeneratePayrollCommand(
    int Year,
    int Month)
    : IRequest<Result<BulkGeneratePayrollResponse>>;