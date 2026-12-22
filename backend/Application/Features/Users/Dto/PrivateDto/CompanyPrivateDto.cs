namespace backend.Application.Features.Users.Dto;

public sealed record CompanyPrivateDto : BasePrivateDto
{
  public required string PublicName { get; init; }
  public string? WebsiteUrl { get; init; }
  public CompanyBillingDataDto? BillingData { get; init; }
  public bool HasBillingData => BillingData is not null; 
}

public sealed record CompanyBillingDataDto(string Nip, string Name, BillingAddressDto CompanyAddress);
