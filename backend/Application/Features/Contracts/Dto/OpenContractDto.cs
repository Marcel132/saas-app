namespace backend.Application.Features.Contracts.Dto;
public sealed record OpenContractDto : BaseContractDto
{
  public bool HasApplied { get; init; }
}