  namespace backend.Domain.Constants;

// NOTE: When you change a value of some const you have to do 
// dotnet ef migrations add / dotnet ef database update

public static class MaxLengths
{
  public const int Status = 50;
  public static class Profile
  {
    public const int Url = 512;
    public const int Bio = 1000;
    public const int Phone = 30;
    public const int Nip = 40;

    public static class Pentester
    {
      public const int Nickname = 100;

      public static class Business
      {
        public const int Name = 512;
      }

      public static class PrivateData
      {
        public const int FirstName = 100;
        public const int LastName = 100;
        public const int ResidentialAddress = 400;
      }
    }
  
    public static class Company
    {
      public const int PublicName = 100;

      public static class BillingData
      {
        public const int Name = 512;
      }
    }

    public static class BillingAddress
    {
      public const int CountryCode = 2;
      public const int City = 100;
      public const int PostalCode = 20;
      public const int Street = 100;
    }
  }

  public static class Contracts
  {
    public static class Contract
    {
      public const int Title = 256;
      public const int Description = 5000;
    }
    public static class ContractRequest
    {
      public const int Title = 256;
      public const int Url = 2048;
      public const int Scope = 2000;
      public const int Credentials = 4000;
    }
  }

  public static class UserConsent
  {
    public const int DocumentVersion = 512;
    public const int Type = 50;
  }
  public static class Permission
  {
    public const int Resource = 50;
    public const int Action = 50;
    public const int Code = Resource + Action + 1;
    public const int Description = 200;
  }
  public static class Role
  {
    public const int Code = 50;
    public const int Name = 50;
  }

  public static class Session
  {
    public const int RefreshTokenHash = 256;
    public const int IpAddress = 256;
    public const int UserAgent = 1024;
  }
}
