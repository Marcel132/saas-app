namespace backend.Application.Features.Contracts.Dto;

public sealed record CompanyContractDto : BaseContractDto
{
  public int NumberOfApplications { get; init; }
}