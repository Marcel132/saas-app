using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Users.Dto;

namespace backend.Application.Features.Users.Queries;

public sealed record GetCompanyProfileByIdQuery(
  Guid CurrentUserId,
  Guid TargetUserId
) : IQuery<CompanyPublicDto>;