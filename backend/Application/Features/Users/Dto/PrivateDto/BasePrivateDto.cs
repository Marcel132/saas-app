using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Users.Dto;

public abstract record BasePrivateDto
{
  public required Guid UserId { get; init; }
  public required string Email { get; init; }
  public required RoleType Role { get; init; }


  public string? Phone { get; init; }
  public string? Bio { get; init; }
  public bool IsActive { get; init; }
  public DateTime CreatedAt { get; init; }
}

public sealed record BillingAddressDto(string CountryCode, string City, string PostalCode, string Street);