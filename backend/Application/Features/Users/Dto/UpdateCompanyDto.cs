using System.ComponentModel.DataAnnotations;

namespace backend.Application.Features.Users.Dto;

public sealed record UpdateCompanyDto
{
  [StringLength(256)]
  [RegularExpression(@"^[^<>]*$")]
  public string? Name { get; init; }

  
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(1000)]
  public string? Bio { get; init; }


  [StringLength(30)]
  [Phone]
  public string? Phone { get; init; }

  [StringLength(100)]
  [RegularExpression(@"^[^<>]*$")]
  public string? City { get; init; }

  [StringLength(100)]
  [RegularExpression(@"^[^<>]*$")]
  public string? Country { get; init; }

  [StringLength(15)]
  [RegularExpression(@"^[^<>]*$")]
  public string? PostalCode { get; init; }

  [StringLength(100)]
  [RegularExpression(@"^[^<>]*$")]
  public string? Street { get; init; }

  [StringLength(256)]
  [Url]
  public string? WebsiteUrl { get; init; }
}