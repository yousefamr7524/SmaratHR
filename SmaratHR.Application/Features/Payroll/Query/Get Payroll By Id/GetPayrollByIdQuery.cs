using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Queries.GetPayrollById;

public sealed record GetPayrollByIdQuery(
    int PayrollId)
    : IRequest<Result<GetPayrollByIdResponse>>; 