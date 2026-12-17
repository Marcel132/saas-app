using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Contracts.Dto;

public abstract record BaseContractDto
{
  public required long ContractId { get; init; }
  public required string Title { get; init; }
  public required string Description { get; init; }
  public decimal PricePerRequest { get; init; }
  public decimal MaxBudget { get; init; }
  public int MaxRequests { get; init; }
  public ContractStatus ContractStatus { get; init; }
  public DateTime CreatedAt { get; init; }
  public DateTime? UpdatedAt { get; init; }
  public DateOnly Deadline { get; init; }
}