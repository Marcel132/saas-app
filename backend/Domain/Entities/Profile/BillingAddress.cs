using backend.Domain.Constants;
using static backend.Domain.Common.DomainNormalizer;

namespace backend.Domain.Entities;

public sealed class BillingAddress
{
  public string CountryCode { get; private set; } = string.Empty; // ISO-2, np. "PL"
  public string City { get; private set; } = string.Empty;
  public string PostalCode { get; private set; } = string.Empty;
  public string Street { get; private set; } = string.Empty;

  private BillingAddress() { } // EF Core

  public BillingAddress(string countryCode, string city, string postalCode, string street)
  {
    var normalizedCountry = NormalizeRequired(countryCode, 2).ToUpperInvariant();
    if (normalizedCountry.Length != 2)
      throw new BadRequestAppException();

    CountryCode = normalizedCountry;
    City = NormalizeRequired(city, MaxLengths.Profile.BillingAddress.City);
    PostalCode = NormalizeRequired(postalCode, MaxLengths.Profile.BillingAddress.PostalCode);
    Street = NormalizeRequired(street, MaxLengths.Profile.BillingAddress.Street);
  }

  public string ToInvoiceAddressLine() => $"{Street}, {PostalCode} {City}";
  public string ToPublicLocation() => $"{City}, {CountryCode}";

  public BillingAddress WithUpdatedFields(string? countryCode,string? city,string? postalCode,string? street)
  {
    return new BillingAddress(
      countryCode ?? CountryCode,
      city ?? City,
      postalCode ?? PostalCode,
      street ?? Street
    );
  }
}