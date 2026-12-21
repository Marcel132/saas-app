namespace backend.Domain.Constants;

// TODO: When you change a value of some const you have to do 
// dotnet ef migrations add / dotnet ef database update
public static class CompanyProfileMaxLengths
{
  public const int Nip = 40;
  public const int Name = 256;
  public const int Phone = 30;
  public const int Country = 100;
  public const int City = 100;
  public const int Street = 100;
  public const int PostalCode = 15;
  public const int Bio = 1000;
  public const int WebsiteUrl = 256;
}