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
  [StringLength(10, MinimumLength = 10)]
  [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "NIP musi składać się z 10 cyfr")]
  public required string Nip { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.Name)]
  public required string Name { get; init; }

  [Required]
  [Phone]
  [StringLength(MaxLengths.Profile.Phone)]
  public required string Phone { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.City)]
  public required string City { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.Country)]
  public required string Country { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.PostalCode)]
  public required string PostalCode { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.Street)]
  public required string Street { get; init; }

  [StringLength(MaxLengths.Profile.Bio)]
  public string? Bio { get; init; }

  [StringLength(MaxLengths.Profile.Url)]
  [Url]
  public string? WebsiteUrl { get; init; }
}