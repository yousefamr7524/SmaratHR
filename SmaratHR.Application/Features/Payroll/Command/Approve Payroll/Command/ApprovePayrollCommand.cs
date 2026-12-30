using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Commands.ApprovePayroll;

public sealed record ApprovePayrollCommand(
    int PayrollId)
    : IRequest<Result>;