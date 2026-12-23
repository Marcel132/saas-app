using System.ComponentModel.DataAnnotations;
using backend.Domain.Constants;

namespace backend.Application.Features.Users.Dto;

public sealed record UpdateCompanyProfileDto
{
  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Company.PublicName)]
  public string? PublicName { get; init; }

  [RegularExpression(@"^[^<>]*$")]
  [StringLength(MaxLengths.Profile.Phone)]
  public string? Phone { get; init; }

  [StringLength(MaxLengths.Profile.Bio)]
  public string? Bio { get; init; }

  [Url]
  [StringLength(MaxLengths.Profile.Url)]
  public string? WebsiteUrl { get; init; }
}