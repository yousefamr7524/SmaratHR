using MediatR;
using SmaratHR.Application.Common.Results;

public record GeneratePayrollCommand(
    int EmployeeId,
    int Month,
    int Year
) : IRequest<Result<int>>;