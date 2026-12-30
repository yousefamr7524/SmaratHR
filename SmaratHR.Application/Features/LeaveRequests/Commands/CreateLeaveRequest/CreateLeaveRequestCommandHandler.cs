using MediatR;
using SmaratHR.API.Services;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveRequests.Errors;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;

public class CreateLeaveRequestCommandHandler
    : IRequestHandler<CreateLeaveRequestCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorageService _fileStorageService;

    public CreateLeaveRequestCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IFileStorageService fileStorageService)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result<int>> Handle(
        CreateLeaveRequestCommand request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
            return Result.Failure<int>(LeaveRequestErrors.EmployeeNotFound);

        var employee = await _unitOfWork.Employees
            .GetByApplicationUserIdAsync(
                _currentUser.UserId,
                cancellationToken);

        if (employee is null)
            return Result.Failure<int>(
                LeaveRequestErrors.EmployeeNotFound);

        var leaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(
            request.LeaveTypeId,
            cancellationToken);

        if (leaveType is null)
            return Result.Failure<int>(
                LeaveRequestErrors.LeaveTypeNotFound);

        if (!leaveType.IsActive)
            return Result.Failure<int>(
                LeaveRequestErrors.LeaveTypeInactive);

        if (request.EndDate < request.StartDate)
            return Result.Failure<int>(
                LeaveRequestErrors.InvalidDateRange);

        var hasOverlap =
            await _unitOfWork.LeaveRequests.HasOverlappingLeaveAsync(
                employee.Id,
                request.StartDate,
                request.EndDate,
                cancellationToken);

        if (hasOverlap)
            return Result.Failure<int>(
                LeaveRequestErrors.OverlappingLeave);

        if (leaveType.RequiresAttachment &&
            request.Attachment is null)
        {
            return Result.Failure<int>(
                LeaveRequestErrors.AttachmentRequired);
        }

        var totalDays =
            request.EndDate.DayNumber -
            request.StartDate.DayNumber + 1;

        int weekendDays = 0;

        for (var date = request.StartDate;
             date <= request.EndDate;
             date = date.AddDays(1))
        {
            if (date.DayOfWeek == DayOfWeek.Friday ||
                date.DayOfWeek == DayOfWeek.Saturday)
            {
                weekendDays++;
            }
        }

        var holidays =
            await _unitOfWork.PublicHolidays.CountBetweenDatesAsync(
                request.StartDate,
                request.EndDate,
                cancellationToken);

        var chargeableDays =
            totalDays - weekendDays - holidays;

        if (chargeableDays <= 0)
            chargeableDays = 0;

        var balance =
            await _unitOfWork.LeaveBalances.GetByEmployeeAndTypeAsync(
                employee.Id,
                leaveType.Id,
                cancellationToken);

        if (balance is null ||
            balance.RemainingDays < chargeableDays)
        {
            return Result.Failure<int>(
                LeaveRequestErrors.InsufficientBalance);
        }

        string? attachmentPath = null;

        if (request.Attachment is not null)
        {
            attachmentPath =
                await _fileStorageService.UploadAsync(
                    request.Attachment,
                    "leaves",
                    cancellationToken);
        }

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employee.Id,
            LeaveTypeId = leaveType.Id,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            RequestedDays = totalDays,
            ChargeableDays = chargeableDays,
            Reason = request.Reason ?? string.Empty,
            AttachmentPath = attachmentPath,
            Status = LeaveRequestStatus.Pending
        };

        await _unitOfWork.LeaveRequests.AddAsync(
            leaveRequest,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success(leaveRequest.Id);
    }
}