using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkGeneratePayroll;

public class BulkGeneratePayrollCommandHandler
    : IRequestHandler<BulkGeneratePayrollCommand,
        Result<BulkGeneratePayrollResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public BulkGeneratePayrollCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<BulkGeneratePayrollResponse>> Handle(
        BulkGeneratePayrollCommand request,
        CancellationToken cancellationToken)
    {
        var employees =
            await _unitOfWork.Employees
                .GetActiveEmployeesAsync(cancellationToken);

        int generated = 0;
        int skipped = 0;

        foreach (var employee in employees)
        {
            var exists =
                await _unitOfWork.Payrolls.ExistsAsync(
                    employee.Id,
                    request.Year,
                    request.Month,
                    cancellationToken);

            if (exists)
            {
                skipped++;
                continue;
            }

            var salary =
                await _unitOfWork.EmployeeSalaries
                    .GetCurrentSalaryAsync(
                        employee.Id,
                        cancellationToken);

            if (salary is null)
            {
                skipped++;
                continue;
            }

            var attendances =
                await _unitOfWork.Attendances
                    .GetMonthlyAttendanceAsync(
                        employee.Id,
                        request.Year,
                        request.Month,
                        cancellationToken);

            var approvedLeaves =
                await _unitOfWork.LeaveRequests
                    .GetApprovedByMonthAsync(
                        employee.Id,
                        request.Year,
                        request.Month,
                        cancellationToken);

            decimal grossSalary =
                salary.BasicSalary +
                salary.HousingAllowance +
                salary.TransportationAllowance +
                salary.OtherAllowance;

            decimal overtimeAmount = 0;
            decimal lateDeduction = 0;
            decimal leaveDeduction = 0;
            decimal bonus = 0;
            decimal otherDeduction = 0;

            var totalOvertimeMinutes =
                attendances.Sum(x => x.OvertimeMinutes);

            decimal hourlyRate =
                salary.BasicSalary / 30m / 8m;

            decimal overtimeRatePerHour =
                hourlyRate * 1.5m;

            overtimeAmount =
                (totalOvertimeMinutes / 60m)
                * overtimeRatePerHour;

            var totalLateMinutes =
                attendances.Sum(x => x.LateMinutes);

            decimal minuteRate =
                hourlyRate / 60m;

            lateDeduction =
                totalLateMinutes * minuteRate;

            decimal dailyRate =
                salary.BasicSalary / 30m;

            foreach (var leave in approvedLeaves)
            {
                if (!leave.LeaveType.IsPaid)
                {
                    leaveDeduction +=
                        leave.ChargeableDays * dailyRate;
                }
            }

            grossSalary += overtimeAmount;
            grossSalary += bonus;

            decimal netSalary =
                grossSalary
                - lateDeduction
                - leaveDeduction
                - salary.InsuranceDeduction
                - salary.TaxDeduction
                - otherDeduction;

            var payroll = new SmaratHR.Domain.Entities.Payroll
            {
                EmployeeId = employee.Id,

                Year = request.Year,

                Month = request.Month,

                PayrollDate =
                    DateOnly.FromDateTime(DateTime.UtcNow),

                Status = PayrollStatus.Draft,

                BasicSalary = salary.BasicSalary,

                HousingAllowance =
                    salary.HousingAllowance,

                TransportationAllowance =
                    salary.TransportationAllowance,

                OtherAllowance =
                    salary.OtherAllowance,

                InsuranceDeduction =
                    salary.InsuranceDeduction,

                TaxDeduction =
                    salary.TaxDeduction,

                OvertimeAmount =
                    Math.Round(overtimeAmount, 2),

                LateDeduction =
                    Math.Round(lateDeduction, 2),

                LeaveDeduction =
                    Math.Round(leaveDeduction, 2),

                Bonus = bonus,

                OtherDeduction =
                    otherDeduction,

                GrossSalary =
                    Math.Round(grossSalary, 2),

                NetSalary =
                    Math.Round(netSalary, 2)
            };

            await _unitOfWork.Payrolls.AddAsync(
                payroll,
                cancellationToken);

            generated++;
        }
        await _unitOfWork.SaveChangesAsync(
    cancellationToken);

        return Result.Success(
            new BulkGeneratePayrollResponse
            {
                Generated = generated,
                Skipped = skipped
            });
    }
}