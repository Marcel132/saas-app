namespace backend.Application.Features.Contracts.Dto;

public sealed record ContractDetailsDto : BaseContractDto
{
  public bool HasApplied { get; init; } = false;
}