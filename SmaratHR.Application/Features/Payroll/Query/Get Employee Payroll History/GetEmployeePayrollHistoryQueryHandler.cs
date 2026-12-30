using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;

namespace SmaratHR.Application.Features.Payrolls.Queries.GetEmployeePayrollHistory;

public class GetEmployeePayrollHistoryQueryHandler
    : IRequestHandler<GetEmployeePayrollHistoryQuery,
        Result<List<GetEmployeePayrollHistoryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeePayrollHistoryQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetEmployeePayrollHistoryResponse>>> Handle(
        GetEmployeePayrollHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(
            request.EmployeeId,
            cancellationToken);

        if (employee is null || employee.IsDeleted)
        {
            return Result.Failure<List<GetEmployeePayrollHistoryResponse>>(
                PayrollErrors.EmployeeNotFound);
        }

        var payrolls = await _unitOfWork.Payrolls
            .GetEmployeePayrollsAsync(
                request.EmployeeId,
                cancellationToken);

        var response = payrolls
            .Select(x => new GetEmployeePayrollHistoryResponse
            {
                PayrollId = x.Id,

                Year = x.Year,

                Month = x.Month,

                GrossSalary = x.GrossSalary,

                NetSalary = x.NetSalary,

                Status = x.Status.ToString(),

                PayrollDate = x.PayrollDate,

                PaidAt = x.PaidAt
            })
            .ToList();

        return Result.Success(response);
    }
}