using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Users.Dto;
using backend.Domain.Common;
using backend.Domain.Constants;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Users.Queries;

public sealed class GetCompanyProfileByIdQueryHandler : IQueryHandler<GetCompanyProfileByIdQuery, CompanyPublicDto>
{
  private readonly IUserQueryRepository _repo;

  public GetCompanyProfileByIdQueryHandler(IUserQueryRepository repo)
  {
    _repo = repo;
  }

  public async Task<Result<CompanyPublicDto>> HandleAsync(GetCompanyProfileByIdQuery query, CancellationToken ct)
  {
    if(Guid.Empty == query.CurrentUserId || Guid.Empty == query.TargetUserId)
      return Result<CompanyPublicDto>.Failure(new Error(
        DomainCodes.General.BadRequest,
        "Guid Id cannot be empty",
        ErrorType.Validation
      ));

    var result = await _repo.GetPublicCompanyProfileByIdAsync(query.TargetUserId, ct);

    if(result is null)
      return Result<CompanyPublicDto>.Failure(new Error(
        DomainCodes.User.NotFound,
        "Not found",
        ErrorType.NotFound
      ));

    return Result<CompanyPublicDto>.Success(result);
  }
}