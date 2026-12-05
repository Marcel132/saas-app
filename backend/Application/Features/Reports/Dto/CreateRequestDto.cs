using System.ComponentModel.DataAnnotations;

namespace backend.Application.Features.Reports.Dto;

public sealed record CreateRequestDto
{
  [Required]
  [Range(1, long.MaxValue)]
  public long ContractId { get; init; }
  
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(256)]
  public required string Title { get; init; }
  
  [Required]
  [Url]
  [StringLength(256)]
  public required string Url { get; init; }
  
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(256)]
  public required string Scope { get; init; }
  
  [Required]
  [StringLength(512)]
  public required string Credentials { get; init; }

  [Required]
  public DateOnly? Deadline { get; init; }
}