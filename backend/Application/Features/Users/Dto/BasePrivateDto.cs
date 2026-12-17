using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Users.Dto;

public abstract record BasePrivateDto
{
  public required Guid Id { get; init; }
  public required string Email { get; init; }
  public required RoleType Role { get; init; }
  public bool IsActive { get; init; }
  public DateTime CreatedAt { get; init; }
  public required string Phone { get; init; }
  public required string Country { get; init; }
  public required string City { get; init; }
  public required string Street { get; init; }
  public required string PostalCode { get; init; }
  public string? Bio { get; init; } = string.Empty;
}