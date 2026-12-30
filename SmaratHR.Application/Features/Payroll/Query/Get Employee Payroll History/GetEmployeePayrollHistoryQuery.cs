using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Queries.GetEmployeePayrollHistory;

public sealed record GetEmployeePayrollHistoryQuery(
    int EmployeeId)
    : IRequest<Result<List<GetEmployeePayrollHistoryResponse>>>;