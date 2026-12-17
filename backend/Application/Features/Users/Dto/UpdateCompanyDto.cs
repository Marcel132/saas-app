using System.ComponentModel.DataAnnotations;
using MaxValues = backend.Domain.Constants.CompanyProfileMaxLengths;

namespace backend.Application.Features.Users.Dto;

public sealed record UpdateCompanyDto
{
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Name)]
  public string? Name { get; init; }


  [StringLength(MaxValues.Phone)]
  [Phone]
  public string? Phone { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.City)]
  public string? City { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Country)]
  public string? Country { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.PostalCode)]
  public string? PostalCode { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Street)]
  public string? Street { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxValues.Bio)]
  public string? Bio { get; init; }

  [StringLength(MaxValues.WebsiteUrl)]
  [Url]
  public string? WebsiteUrl { get; init; }
}