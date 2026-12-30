using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Commands.DeletePayroll;

public sealed record DeletePayrollCommand(
    int PayrollId)
    : IRequest<Result>;