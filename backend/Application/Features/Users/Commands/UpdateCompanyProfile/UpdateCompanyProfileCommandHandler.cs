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

    if(user.CompanyProfile is null)
      return Result.Failure(new Error(
        DomainCodes.Auth.Forbidden,
        "Your're not allowed to use this method",
        ErrorType.Forbidden
      ));

    user.CompanyProfile.UpdateProfile(
      publicName: command.Command.PublicName,
      bio: command.Command.Bio,
      phone: command.Command.Phone,
      websiteUrl: command.Command.WebsiteUrl
    );

    await _unitOfWork.SaveChangesAsync(ct);

    return Result.Success();
  }
}