using System.ComponentModel.DataAnnotations;
using backend.Domain.Constants;

namespace backend.Application.Features.Auth.Dto;

public sealed record RegisterCompanyRequestDto
{
  [Required]
  [EmailAddress]
  [StringLength(254)]
  public required string Email { get; init; }

  [Required]
  [StringLength(64, MinimumLength = 8)]
  public required string Password { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.PublicName)]
  public required string PublicName { get; init; }

  [Phone]
  [StringLength(MaxLengths.Profile.Phone)]
  public string? Phone { get; init; }

  [StringLength(MaxLengths.Profile.Bio)]
  public string? Bio { get; init; }

  [Url]
  [StringLength(MaxLengths.Profile.Url)]
  public string? WebsiteUrl { get; init; }
}