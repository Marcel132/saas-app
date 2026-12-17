using System.ComponentModel.DataAnnotations;
using MaxValues = backend.Domain.Constants.ContractRequestMaxLengths;

namespace backend.Application.Features.Reports.Dto;

public sealed record CreateRequestDto
{
  [Required]
  [Range(1, long.MaxValue)]
  public long ContractId { get; init; }
  
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Title)]
  public required string Title { get; init; }
  
  [Required]
  [Url]
  [StringLength(MaxValues.Url)]
  public required string Url { get; init; }
  
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Scope)]
  public required string Scope { get; init; }
  
  [Required]
  [StringLength(MaxValues.Credentials)]
  public required string Credentials { get; init; }

  [Required]
  public DateOnly? Deadline { get; init; }
}