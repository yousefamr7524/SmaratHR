using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Authentication.CreateHR;

public record CreateHRCommand(
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,

    string FirstName,
    string LastName,
    string MobileNumber,

    int DepartmentId,
    int PositionId

) : IRequest<Result<CreateHRResponse>>;