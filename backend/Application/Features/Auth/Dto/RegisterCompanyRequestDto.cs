using System.ComponentModel.DataAnnotations;
using MaxValues = backend.Domain.Constants.CompanyProfileMaxLengths;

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
  [StringLength(MaxValues.Name)]
  public required string Name { get; init; }

  [Required]
  [Phone]
  [StringLength(MaxValues.Phone)]
  public required string Phone { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.City)]
  public required string City { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Country)]
  public required string Country { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.PostalCode)]
  public required string PostalCode { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Street)]
  public required string Street { get; init; }

  [StringLength(MaxValues.Bio)]
  public string? Bio { get; init; }

  [StringLength(MaxValues.WebsiteUrl)]
  [Url]
  public string? WebsiteUrl { get; init; }
}