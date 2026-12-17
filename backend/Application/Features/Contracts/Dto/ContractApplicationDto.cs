using backend.Domain.Entities.Enum;
namespace backend.Application.Features.Contracts.Dto;

public sealed record ContractApplicationDto
{
  public required long ApplicationId { get; init; }
  public required long ContractId { get; init; }
  public required Guid CandidateId { get; init; }
  public string FirstName { get; init; } = string.Empty;
  public string LastName { get; init; } = string.Empty;
  public string NickName { get; init; } = string.Empty;
  public string? Bio { get; init; }
  public ContractApplicationStatus Status { get; init; }
  public DateTime AppliedAt { get; init; }
}
