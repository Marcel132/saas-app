namespace backend.Application.Features.Contracts.Dto;

public sealed record PublicContractDto : BaseContractDto
{
  public string? AuthorName { get; init; }
}