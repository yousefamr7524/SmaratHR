using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IDepartmentRepository Departments { get; }

    IPositionRepository Positions { get; }

    IEmployeeRepository Employees { get; }

    ILeaveTypeRepository LeaveTypes { get; }

    ILeaveBalanceRepository LeaveBalances { get; }

    ILeaveRequestRepository LeaveRequests { get; }

    IPublicHolidayRepository PublicHolidays { get; }
    IAttendanceRepository Attendances { get; }
    IEmployeeSalaryRepository EmployeeSalaries { get; }
    ISalaryStructureRepository SalaryStructures { get; }
    IPayrollRepository Payrolls { get; }
    IWorkShiftRepository WorkShifts { get; }
    IAuditLogRepository AuditLogs { get; }
    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}