using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;

namespace SmaratHR.Application.Features.Payrolls.Queries.GetPayrollById;

public class GetPayrollByIdQueryHandler
    : IRequestHandler<GetPayrollByIdQuery, Result<GetPayrollByIdResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPayrollByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetPayrollByIdResponse>> Handle(
        GetPayrollByIdQuery request,
        CancellationToken cancellationToken)
    {
        var payroll = await _unitOfWork.Payrolls
            .GetDetailsByIdAsync(
                request.PayrollId,
                cancellationToken);

        if (payroll is null)
        {
            return Result.Failure<GetPayrollByIdResponse>(
                PayrollErrors.NotFound);
        }

        return Result.Success(
            new GetPayrollByIdResponse
            {
                Id = payroll.Id,

                EmployeeId = payroll.EmployeeId,

                EmployeeCode = payroll.Employee.EmployeeCode,

                EmployeeName =
                    $"{payroll.Employee.FirstName} {payroll.Employee.LastName}",

                Year = payroll.Year,

                Month = payroll.Month,

                BasicSalary = payroll.BasicSalary,

                HousingAllowance = payroll.HousingAllowance,

                TransportationAllowance = payroll.TransportationAllowance,

                OtherAllowance = payroll.OtherAllowance,

                OvertimeAmount = payroll.OvertimeAmount,

                LateDeduction = payroll.LateDeduction,

                LeaveDeduction = payroll.LeaveDeduction,

                Bonus = payroll.Bonus,

                OtherDeduction = payroll.OtherDeduction,

                InsuranceDeduction = payroll.InsuranceDeduction,

                TaxDeduction = payroll.TaxDeduction,

                GrossSalary = payroll.GrossSalary,

                NetSalary = payroll.NetSalary,

                Status = payroll.Status.ToString(),

                PayrollDate = payroll.PayrollDate,

                ApprovedAt = payroll.ApprovedAt,

                PaidAt = payroll.PaidAt
            });
    }
}