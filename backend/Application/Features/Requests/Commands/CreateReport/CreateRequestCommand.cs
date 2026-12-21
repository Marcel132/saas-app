using backend.Application.Abstractions.CQRS;

namespace backend.Application.Features.Reports.Commands;

public sealed record CreateRequestCommand(
  Guid UserId,
  long ContractId,
  string Title,
  string Url,
  string Scope,
  string Credentials,
  DateOnly Deadline
) : ICommand;