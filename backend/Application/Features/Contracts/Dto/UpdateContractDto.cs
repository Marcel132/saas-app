using System.ComponentModel.DataAnnotations;
using backend.Domain.Constants;

namespace backend.Application.Features.Contracts.Dto;

public sealed record UpdateContractDto
{
  [StringLength(MaxLengths.Contracts.Contract.Title)]
  [RegularExpression(@"^[^<>]*$")]
  public string? Title { get; init; }

  [StringLength(MaxLengths.Contracts.Contract.Description)]
  [RegularExpression(@"^[^<>]*$")]
  public string? Description { get; init; }

  [Range((double)DomainRules.Contract.MinPricePerReq, (double)DomainRules.Contract.MaxPricePerReq)]
  public decimal? PricePerRequest { get; init; }

  [Range(DomainRules.Contract.MaxRequests, DomainRules.Contract.MaxRequests)]
  public int? MaxRequests { get; init; }
  public DateTime? NewRecruitmentDeadline { get; init; }
}