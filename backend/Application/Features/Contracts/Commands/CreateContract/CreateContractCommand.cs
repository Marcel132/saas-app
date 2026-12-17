using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;

namespace backend.Application.Features.Contracts.Commands;

public sealed record CreateContractCommand(
  Guid AuthorId,
  CreateContractDto Request
) : ICommand;