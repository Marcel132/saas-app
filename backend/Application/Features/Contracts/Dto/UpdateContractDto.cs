using System.ComponentModel.DataAnnotations;

namespace backend.Application.Features.Contracts.Dto;

public sealed record UpdateContractDto
{
  [StringLength(255)]
  public string? Title { get; init; }

  [StringLength(1500)]
  public string? Description { get; init; }

  [Range(1, 1_000_000)]
  public decimal? PricePerRequest { get; init; }

  [Range(1, 10_000)]
  public int? MaxRequests { get; init; }
  public DateTime? NewDeadline { get; init; }
}