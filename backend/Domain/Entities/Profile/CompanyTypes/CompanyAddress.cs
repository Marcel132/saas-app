using backend.Domain.Constants;
using static backend.Domain.Common.DomainNormalizer;

namespace backend.Domain.Entities;

public sealed class CompanyAddress
{
  public string CountryCode { get; private set; } = string.Empty; // ISO-2, np. "PL"
  public string City { get; private set; } = string.Empty;
  public string PostalCode { get; private set; } = string.Empty;
  public string Street { get; private set; } = string.Empty;

  private CompanyAddress() { } // EF Core

  public CompanyAddress(string countryCode, string city, string postalCode, string street)
  {
    var normalizedCountry = NormalizeRequired(countryCode, 2).ToUpperInvariant();
    if (normalizedCountry.Length != 2)
      throw new BadRequestAppException();

    CountryCode = normalizedCountry;
    City = NormalizeRequired(city, MaxLengths.Profile.Company.BillingData.Address.City);
    PostalCode = NormalizeRequired(postalCode, MaxLengths.Profile.Company.BillingData.Address.PostalCode);
    Street = NormalizeRequired(street, MaxLengths.Profile.Company.BillingData.Address.Street);
  }

  public string ToInvoiceAddressLine() => $"{Street}, {PostalCode} {City}";
  public string ToPublicLocation() => $"{City}, {CountryCode}";
}