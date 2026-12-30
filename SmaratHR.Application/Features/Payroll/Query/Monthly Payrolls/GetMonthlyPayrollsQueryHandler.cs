using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Queries.GetMonthlyPayrolls;

public class GetMonthlyPayrollsQueryHandler
    : IRequestHandler<GetMonthlyPayrollsQuery,
        Result<List<GetMonthlyPayrollsResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetMonthlyPayrollsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetMonthlyPayrollsResponse>>> Handle(
        GetMonthlyPayrollsQuery request,
        CancellationToken cancellationToken)
    {
        var payrolls = await _unitOfWork.Payrolls
            .GetByMonthAsync(
                request.Year,
                request.Month,
                cancellationToken);

        var response = payrolls
            .Select(x => new GetMonthlyPayrollsResponse
            {
                PayrollId = x.Id,

                EmployeeId = x.EmployeeId,

                EmployeeCode = x.Employee.EmployeeCode,

                EmployeeName =
                    $"{x.Employee.FirstName} {x.Employee.LastName}",

                GrossSalary = x.GrossSalary,

                NetSalary = x.NetSalary,

                Status = x.Status.ToString(),

                PayrollDate = x.PayrollDate
            })
            .ToList();

        return Result.Success(response);
    }
}