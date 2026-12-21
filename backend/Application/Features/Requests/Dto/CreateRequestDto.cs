using System.ComponentModel.DataAnnotations;
using backend.Domain.Constants;

namespace backend.Application.Features.Reports.Dto;

public sealed record CreateRequestDto
{
  [Required]
  [Range(1, long.MaxValue)]
  public long ContractId { get; init; }
  
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Contracts.ContractRequest.Title)]
  public required string Title { get; init; }
  
  [Required]
  [Url]
  [StringLength(MaxLengths.Contracts.ContractRequest.Url)]
  public required string Url { get; init; }
  
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Contracts.ContractRequest.Scope)]
  public required string Scope { get; init; }
  
  [Required]
  [StringLength(DomainRules.ContractRequest.MaxCredentialsPlainTextLength)]
  public required string Credentials { get; init; }

  [Required]
  public DateOnly? Deadline { get; init; }
}