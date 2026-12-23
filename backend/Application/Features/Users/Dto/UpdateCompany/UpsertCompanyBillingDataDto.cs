using System.ComponentModel.DataAnnotations;
using backend.Domain.Constants;

namespace backend.Application.Features.Users.Dto;

public sealed record UpsertCompanyBillingDataDto
{
  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Nip)]
  public required string Nip { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.BillingData.Name)]
  public required string Name { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [Length(2, MaxLengths.Profile.BillingAddress.CountryCode)]
  public required string CountryCode { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.BillingAddress.City)]
  public required string City { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.BillingAddress.PostalCode)]
  public required string PostalCode { get; init; }

  [Required]
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.BillingAddress.Street)]
  public required string Street { get; init; }
}