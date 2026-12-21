using backend.Domain.Constants;
using backend.Domain.Entities.Records;

namespace backend.Domain.Entities;

public class CompanyProfile
{
  public Guid UserId { get; private set; }
  public string Nip { get; private set; } = string.Empty;
  public string Name { get; private set; } = string.Empty;
  public string Phone { get; private set; } = string.Empty;
  public string Country { get; private set; } = string.Empty;
  public string City { get; private set; } = string.Empty;
  public string Street { get; private set; } = string.Empty;
  public string PostalCode { get; private set; } = string.Empty;
  public string? Bio { get; private set; }
  public string? WebsiteUrl { get; private set; }

  private CompanyProfile() { }

  public User User { get; private set; } = null!;


  public CompanyProfile(Guid userId, CompanyProfileRecord data)
  {
    ValidateData(userId, data);


    UserId = userId;
    Nip = data.Nip;
    Name = data.Name;
    Phone = data.Phone;
    Country = data.Country;
    City = data.City;
    Street = data.Street;
    PostalCode = data.PostalCode;
    Bio = data.Bio;
    WebsiteUrl = data.WebsiteUrl;
  }

  public void Anonymize()
  {
    Nip = $"del_{UserId:N}";
    Name = string.Empty;
    Phone = string.Empty;
    Country = string.Empty;
    City = string.Empty;
    Street = string.Empty;
    PostalCode = string.Empty;
    Bio = null;
    WebsiteUrl = null;
  }

  public void UpdateProfile(
    string? name,
    string? phone,
    string? country,
    string? city,
    string? street,
    string? postalCode,
    string? bio,
    string? websiteUrl)
  {
    if (name is not null)
    {
      if (string.IsNullOrWhiteSpace(name) || name.Length > MaxLengths.Profile.Company.Name)
        throw new BadRequestAppException();
      Name = name;
    }

    if (phone is not null)
    {
      if (string.IsNullOrWhiteSpace(phone) || phone.Length > MaxLengths.Profile.Phone)
        throw new BadRequestAppException();
      Phone = phone;
    }

    if (country is not null)
    {
      if (string.IsNullOrWhiteSpace(country) || country.Length > MaxLengths.Profile.Company.Country)
        throw new BadRequestAppException();
      Country = country;
    }

    if (city is not null)
    {
      if (string.IsNullOrWhiteSpace(city) || city.Length > MaxLengths.Profile.Company.City)
        throw new BadRequestAppException();
      City = city;
    }

    if (street is not null)
    {
      if (string.IsNullOrWhiteSpace(street) || street.Length > MaxLengths.Profile.Company.Street)
        throw new BadRequestAppException();
      Street = street;
    }

    if (postalCode is not null)
    {
      if (string.IsNullOrWhiteSpace(postalCode) || postalCode.Length > MaxLengths.Profile.Company.PostalCode)
        throw new BadRequestAppException();
      PostalCode = postalCode;
    }

    if (bio is not null)
    {
      if (bio.Length > MaxLengths.Profile.Bio)
        throw new BadRequestAppException();
      Bio = bio;
    }

    if (websiteUrl is not null)
    {
      if (websiteUrl.Length > MaxLengths.Profile.Url || !IsValidUrl(websiteUrl))
        throw new BadRequestAppException();
      WebsiteUrl = websiteUrl;
    }
  }

  private static bool IsValidUrl(string? url)
  {
    if (string.IsNullOrWhiteSpace(url))
      return true;

    return Uri.TryCreate(url, UriKind.Absolute, out var uri)
      && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
  }
  private static void ValidateData(Guid userId, CompanyProfileRecord data)
  {
    if (userId == Guid.Empty)
      throw new BadRequestAppException();
    if (string.IsNullOrWhiteSpace(data.Nip) || data.Nip.Length > MaxLengths.Profile.Nip)
      throw new BadRequestAppException();
    if (string.IsNullOrWhiteSpace(data.Name) || data.Name.Length > MaxLengths.Profile.Company.Name)
      throw new BadRequestAppException();
    if (string.IsNullOrWhiteSpace(data.Phone) || data.Phone.Length > MaxLengths.Profile.Phone)
      throw new BadRequestAppException();
    if (string.IsNullOrWhiteSpace(data.Country) || data.Country.Length > MaxLengths.Profile.Company.Country)
      throw new BadRequestAppException();
    if (string.IsNullOrWhiteSpace(data.City) || data.City.Length > MaxLengths.Profile.Company.City)
      throw new BadRequestAppException();
    if (string.IsNullOrWhiteSpace(data.Street) || data.Street.Length > MaxLengths.Profile.Company.Street)
      throw new BadRequestAppException();
    if (string.IsNullOrWhiteSpace(data.PostalCode) || data.PostalCode.Length > MaxLengths.Profile.Company.PostalCode)
      throw new BadRequestAppException();
    if (data.Bio is not null && data.Bio.Length > MaxLengths.Profile.Bio)
      throw new BadRequestAppException();
    if (data.WebsiteUrl is not null && (data.WebsiteUrl.Length > MaxLengths.Profile.Url || !IsValidUrl(data.WebsiteUrl)))
      throw new BadRequestAppException();
  }
}