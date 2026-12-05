using System.ComponentModel.DataAnnotations;
namespace backend.Application.Features.Contracts.Dto;

public sealed record ContractRequestDto
{
  [Required]
  [StringLength(255)]
  public required string Title { get; init; }

  [Required]
  [StringLength(1500)]
  public required string Description { get; init; }

  [Range(1, 1000000)]
  public decimal PricePerRequest { get; init; }
  
  [Range(1, 10000)]
  public int MaxRequests {get; init; }

  [Required]
  public DateOnly? Deadline { get; init; }
}