using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;

namespace backend.Application.Features.Contracts.Queries;

public sealed record GetContractByIdQuery(
  long ContractId,
  Guid? UserId
) : IQuery<ContractDetailsDto>;