using System.ComponentModel.DataAnnotations;
using ContractConstraints = backend.Domain.Constants.ContractConstraints;

namespace backend.Application.Features.Contracts.Dto;

public sealed record CreateContractDto
{
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(ContractConstraints.TitleMaxLength)]
  public required string Title { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(ContractConstraints.DescriptionMaxLength)]
  public required string Description { get; init; }

  [Range((double)ContractConstraints.MinPricePerReq, (double)ContractConstraints.MaxPricePerReq)]
  public decimal PricePerRequest { get; init; }

  [Range(ContractConstraints.MinRequests, ContractConstraints.MaxRequests)]
  public int MaxRequests { get; init; }

  [Required]
  public DateOnly? RecruitmentDeadline { get; init; }
}