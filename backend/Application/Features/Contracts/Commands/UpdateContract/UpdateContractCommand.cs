using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;

namespace backend.Application.Features.Contracts.Commands;

public sealed record UpdateContractCommand(
  Guid UserId,
  long ContractId,
  UpdateContractDto Request
) : ICommand;