using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Payrolls.Errors;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.Payroll.Command.GeneratePayroll;

public class GeneratePayrollCommandHandler
    : IRequestHandler<GeneratePayrollCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GeneratePayrollCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        GeneratePayrollCommand request,
        CancellationToken cancellationToken)

    {
        var employee =
    await _unitOfWork.Employees.GetByIdAsync(
        request.EmployeeId,
        cancellationToken);

        if (employee is null || employee.IsDeleted)
        {
            return Result.Failure<int>(
                PayrollErrors.EmployeeNotFound);
        }
        var exists =
    await _unitOfWork.Payrolls.ExistsAsync(
        request.EmployeeId,
        request.Year,
        request.Month,
        cancellationToken);

        if (exists)
        {
            return Result.Failure<int>(
                PayrollErrors.PayrollAlreadyGenerated);
        }
        var salary =
    await _unitOfWork.EmployeeSalaries
        .GetCurrentSalaryAsync(
            request.EmployeeId,
            cancellationToken);

        if (salary is null)
        {
            return Result.Failure<int>(
                PayrollErrors.EmployeeSalaryNotFound);
        }
        var attendances =
    await _unitOfWork.Attendances
        .GetMonthlyAttendanceAsync(
            request.EmployeeId,
            request.Year,
            request.Month,
            cancellationToken);
        var approvedLeaves =
    await _unitOfWork.LeaveRequests
        .GetApprovedByMonthAsync(
            request.EmployeeId,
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
            totalOvertimeMinutes / 60m *
            overtimeRatePerHour;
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
                    leave.ChargeableDays *
                    dailyRate;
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

            PayrollDate = DateOnly.FromDateTime(DateTime.UtcNow),

            Status = PayrollStatus.Draft,

            BasicSalary = salary.BasicSalary,

            HousingAllowance = salary.HousingAllowance,

            TransportationAllowance = salary.TransportationAllowance,

            OtherAllowance = salary.OtherAllowance,

            InsuranceDeduction = salary.InsuranceDeduction,

            TaxDeduction = salary.TaxDeduction,

            OvertimeAmount = Math.Round(
        overtimeAmount,
        2),

            LateDeduction = Math.Round(
        lateDeduction,
        2),

            LeaveDeduction = Math.Round(
        leaveDeduction,
        2),

            Bonus = bonus,

            OtherDeduction = otherDeduction,

            GrossSalary = Math.Round(
        grossSalary,
        2),

            NetSalary = Math.Round(
        netSalary,
        2)
        };
        await _unitOfWork.Payrolls.AddAsync(
    payroll,
    cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success(payroll.Id);
    }
}