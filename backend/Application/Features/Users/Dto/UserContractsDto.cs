using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Users.Dto;

public sealed record UserContractsDto
{
  public long ContractId { get; init; }  
  public string Title { get; init; } = string.Empty;
  public string Description { get; init; } = string.Empty;
  public decimal Price { get; init; }
  public ContractStatus ContractStatus { get; init; }
  public DateTime CreatedAt { get; init; }
  public DateTime Deadline { get; init; }
}