using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Commands.PayPayroll;

public sealed record PayPayrollCommand(
    int PayrollId)
    : IRequest<Result>;