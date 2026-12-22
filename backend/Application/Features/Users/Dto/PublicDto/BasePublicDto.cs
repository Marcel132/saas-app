namespace backend.Application.Features.Users.Dto;

public abstract record BasePublicDto
{
  public required Guid UserId { get; init; }
  public string? Bio { get; init; }
  public string? WebsiteUrl { get; init; }

}