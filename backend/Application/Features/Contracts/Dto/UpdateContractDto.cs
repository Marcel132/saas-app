using System.ComponentModel.DataAnnotations;
using ContractConstraints = backend.Domain.Constants.ContractConstraints;

namespace backend.Application.Features.Contracts.Dto;

public sealed record UpdateContractDto
{
  [StringLength(ContractConstraints.TitleMaxLength)]
  [RegularExpression(@"^[^<>]*$")]
  public string? Title { get; init; }

  [StringLength(ContractConstraints.DescriptionMaxLength)]
  [RegularExpression(@"^[^<>]*$")]
  public string? Description { get; init; }

  [Range((double)ContractConstraints.MinPricePerReq, (double)ContractConstraints.MaxPricePerReq)]
  public decimal? PricePerRequest { get; init; }

  [Range(ContractConstraints.MaxRequests, ContractConstraints.MaxRequests)]
  public int? MaxRequests { get; init; }
  public DateTime? NewRecruitmentDeadline { get; init; }
}