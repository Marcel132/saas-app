namespace backend.Application.Features.Users.Dto;

public sealed record CompanyPrivateDto : BasePrivateDto
{
  public required string Nip { get; init; }
  public required string Name { get; init; }
  public string? WebsiteUrl { get; init; } = string.Empty;

  public HashSet<string> Roles { get; init; } = [];
  public HashSet<string> Permissions { get; init; } = [];
}