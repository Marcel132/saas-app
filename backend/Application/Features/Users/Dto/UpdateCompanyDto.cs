using System.ComponentModel.DataAnnotations;
using backend.Domain.Constants;

namespace backend.Application.Features.Users.Dto;

public sealed record UpdateCompanyDto
{
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.BillingData.Name)]
  public string? Name { get; init; }


  [StringLength(MaxLengths.Profile.Phone)]
  [Phone]
  public string? Phone { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.BillingAddress.City)]
  public string? City { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.BillingAddress.CountryCode)]
  public string? Country { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.BillingAddress.PostalCode)]
  public string? PostalCode { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.BillingAddress.Street)]
  public string? Street { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Bio)]
  public string? Bio { get; init; }

  [StringLength(MaxLengths.Profile.Url)]
  [Url]
  public string? WebsiteUrl { get; init; }
}