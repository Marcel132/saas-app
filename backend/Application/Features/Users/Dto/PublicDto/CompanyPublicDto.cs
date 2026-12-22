namespace backend.Application.Features.Users.Dto;

public sealed record CompanyPublicDto : BasePublicDto
{
  public required string PublicName { get; init; }
}