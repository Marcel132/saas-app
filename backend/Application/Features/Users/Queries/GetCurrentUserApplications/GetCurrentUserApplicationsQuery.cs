using backend.Application.Features.Users.Dto;
using backend.Application.Abstractions.CQRS;
using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Users.Queries;

public sealed record GetCurrentUserApplicationsQuery(
  Guid UserId,
  ContractApplicationStatus? Status
) : IQuery<List<UserApplicationsDto>>;