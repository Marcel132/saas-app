using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Users.Dto;

public sealed record UserApplicationsDto
{
  public long ApplicationId { get; init; }
  public long ContractId { get; init; }
  public required string Title { get; init; }
  public decimal PricePerRequest{ get; init; }
  public decimal MaxBudget { get; init; }
  public int MaxRequests { get; init; }
  public ContractApplicationStatus Status { get; init; }
  public DateTime AppliedAt { get; init; }
}