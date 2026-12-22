using backend.Domain.Constants;
using static backend.Domain.Common.DomainNormalizer;

namespace backend.Domain.Entities;

public sealed class CompanyBillingData
{
  public string Nip { get; private set; } = string.Empty;
  public string Name { get; private set; } = string.Empty;
  public BillingAddress Address { get; private set; } = null!;

  private CompanyBillingData() { } // EF Core

  public CompanyBillingData(string nip, string name, BillingAddress address)
  {
    var normalizedNip = nip?.Replace("-", "").Replace(" ", "").Trim() ?? "";
    Nip = NormalizeRequired(normalizedNip, MaxLengths.Profile.Nip);
    Name = NormalizeRequired(name, MaxLengths.Profile.Company.BillingData.Name);
    Address = address ?? throw new BadRequestAppException();
  }
  public void Update(string? nip, string? name)
  {
    if (nip is not null)
    {
      var normalizedNip = nip.Replace("-", "").Replace(" ", "").Trim();
      Nip = NormalizeRequired(normalizedNip, MaxLengths.Profile.Nip);
    }

    if (name is not null)
      Name = NormalizeRequired(name, MaxLengths.Profile.Company.BillingData.Name);
  }

  public void UpdateAddress(string? countryCode, string? city, string? postalCode, string? street)
  {
    Address = Address.WithUpdatedFields(countryCode, city, postalCode, street);
  }
}