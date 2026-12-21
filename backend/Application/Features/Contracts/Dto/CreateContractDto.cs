using System.ComponentModel.DataAnnotations;
using backend.Domain.Constants;

namespace backend.Application.Features.Contracts.Dto;

public sealed record CreateContractDto
{
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Contracts.Contract.Title)]
  public required string Title { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Contracts.Contract.Description)]
  public required string Description { get; init; }

  [Range((double)DomainRules.Contract.MinPricePerReq, (double)DomainRules.Contract.MaxPricePerReq)]
  public decimal PricePerRequest { get; init; }

  [Range(DomainRules.Contract.MinRequests, DomainRules.Contract.MaxRequests)]
  public int MaxRequests { get; init; }

  [Required]
  public DateOnly? RecruitmentDeadline { get; init; }
}