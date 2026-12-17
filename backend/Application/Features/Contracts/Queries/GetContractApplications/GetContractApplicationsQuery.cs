using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;

namespace backend.Application.Features.Contracts.Queries;

public sealed record GetContractApplicationsQuery(
  Guid UserId,
  long ContractId
) : IQuery<List<ContractApplicationDto>>;