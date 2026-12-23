using backend.Application.Abstractions.CQRS;
using backend.Domain.Common;
using backend.Domain.Constants;
using backend.Domain.Interfaces;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Users.Commands;

public sealed class UpsertCompanyBillingDataCommandHandler : ICommandHandler<UpsertCompanyBillingDataCommand>
{
  private readonly IUserRepository _repo;
  private readonly IUnitOfWork _unitOfWork;

  public UpsertCompanyBillingDataCommandHandler(IUserRepository repo, IUnitOfWork unitOfWork)
  {
    _repo = repo;
    _unitOfWork = unitOfWork;
  }

  public async Task<Result> HandleAsync(UpsertCompanyBillingDataCommand command, CancellationToken ct)
  {
    var user = await _repo.GetByIdAsync(command.CurrentUserId, ct);

    if(user is null)
      return Result.Failure(new Error(
        DomainCodes.Auth.Unauthorized,
        "You're not authorized to use this method",
        ErrorType.Unauthorized
      ));

    if(user.Id != command.CurrentUserId)
      return Result.Failure(new Error(
        DomainCodes.Auth.Forbidden,
        "You're not allowed to modify this profile",
        ErrorType.Forbidden
      ));

    if (user.CompanyProfile is null)
      return Result.Failure(new Error(
        DomainCodes.Auth.Forbidden,
        "You're not allowed to use this method",
        ErrorType.Forbidden
      ));

    user.CompanyProfile.UpdateBillingData(
      command.Dto.Nip,
      command.Dto.Name
    );

    user.CompanyProfile.UpdateAddress(
      command.Dto.CountryCode,
      command.Dto.City,
      command.Dto.PostalCode,
      command.Dto.Street
    );

    await _unitOfWork.SaveChangesAsync(ct);

    return Result.Success();
  }
}