using backend.Domain.Constants;
using backend.Domain.Entities.Records;
using static backend.Domain.Common.DomainNormalizer;

namespace backend.Domain.Entities;

public class CompanyProfile
{
  public Guid UserId { get; private set; }
  public string PublicName { get; private set; } = string.Empty;
  public string? Phone { get; private set; }
  public string? Bio { get; private set; }
  public string? WebsiteUrl { get; private set; }

  public CompanyBillingData? BillingData { get; private set; }
  public bool HasBillingData => BillingData is not null;

  public User User { get; private set; } = null!;

  private CompanyProfile() { } // EF Core

  public CompanyProfile(Guid userId, CompanyProfileRecord data)
  {
    if (userId == Guid.Empty)
      throw new BadRequestAppException();

    UserId = userId;
    PublicName = NormalizeRequired(data.PublicName, MaxLengths.Profile.Company.PublicName);
    Phone = NormalizeOptional(data.Phone, MaxLengths.Profile.Phone);
    Bio = NormalizeOptional(data.Bio, MaxLengths.Profile.Bio);
    WebsiteUrl = NormalizeUrl(data.WebsiteUrl);
    BillingData = data.BillingData;
  }

  public void UpdateProfile(string? publicName, string? phone, string? bio, string? websiteUrl)
  {
    if (publicName is not null)
      PublicName = NormalizeRequired(publicName, MaxLengths.Profile.Company.PublicName);

    if (phone is not null)
      Phone = NormalizeOptional(phone, MaxLengths.Profile.Phone);

    if (bio is not null)
      Bio = NormalizeOptional(bio, MaxLengths.Profile.Bio);

    if (websiteUrl is not null)
      WebsiteUrl = NormalizeUrl(websiteUrl);
  }

  public void UpdateBillingData(string? nip, string? name)
  {
    if (BillingData is null)
      throw new BadRequestAppException();

    BillingData.Update(nip, name);
  }

  public void UpdateAddress(string? countryCode, string? city, string? postalCode, string? street)
  {
    if (BillingData is null)
      throw new BadRequestAppException();

    BillingData.UpdateAddress(countryCode, city, postalCode, street);
  }
  public void SetBillingData(CompanyBillingData data)
  {
    BillingData = data ?? throw new BadRequestAppException();
  }

  public void Anonymize()
  {
    PublicName = $"deleted_{UserId:N}";
    Phone = null;
    Bio = null;
    WebsiteUrl = null;
    BillingData = null;
  }
}