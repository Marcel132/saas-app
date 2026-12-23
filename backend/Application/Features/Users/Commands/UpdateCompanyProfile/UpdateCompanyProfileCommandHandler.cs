using backend.Application.Abstractions.CQRS;
using backend.Domain.Common;
using backend.Domain.Constants;
using backend.Domain.Interfaces;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Users.Commands;

public sealed class UpdateCompanyProfileCommandHandler : ICommandHandler<UpdateCompanyProfileCommand>
{
  private readonly IUserRepository _repo;
  private readonly IUnitOfWork _unitOfWork;

  public UpdateCompanyProfileCommandHandler(IUserRepository repo, IUnitOfWork unitOfWork)
  {
    _repo = repo;
    _unitOfWork = unitOfWork;
  }

  public async Task<Result> HandleAsync(UpdateCompanyProfileCommand command, CancellationToken ct)
  {
    var user = await _repo.GetByIdAsync(command.CurrentUserId, ct);

    if(user is null)
      return Result.Failure(new Error(
        DomainCodes.Auth.Unauthorized,
        "You're not authorized to use this method",
        ErrorType.Unauthorized
      ));

    if (user.Id != command.CurrentUserId)
      return Result.Failure(new Error(
        DomainCodes.Auth.Forbidden,
        "You're not allowed to modify this profile",
        ErrorType.Forbidden
      ));

    if(user.CompanyProfile is null)
      return Result.Failure(new Error(
        DomainCodes.Auth.Forbidden,
        "You're not allowed to modify this profile",
        ErrorType.Forbidden
      ));

    user.CompanyProfile.UpdateProfile(
      publicName: command.Dto.PublicName,
      bio: command.Dto.Bio,
      phone: command.Dto.Phone,
      websiteUrl: command.Dto.WebsiteUrl
    );

    await _unitOfWork.SaveChangesAsync(ct);

    return Result.Success();
  }
}