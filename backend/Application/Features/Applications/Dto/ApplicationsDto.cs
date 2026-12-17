using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Applications.Dto;

public sealed record ApplicationDto
{
  public required long ApplicationId { get; init; }
  public required long ContractId { get; init; }
  public required string Title { get; init; }
  public decimal PricePerRequests { get; init; }
  public decimal MaxBudget { get; init; }
  public int MaxRequests { get; init; }
  public ContractApplicationStatus Status { get; init; }
  public DateTime AppliedAt { get; init; }

}