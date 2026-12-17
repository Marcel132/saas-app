using backend.Application.Features.Users.Dto;
using backend.Application.Abstractions.CQRS;
using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Users.Queries;

public sealed record GetCurrentUserContractsQuery(
  Guid UserId,
  ContractStatus? Status
) : IQuery<List<UserContractsDto>>;