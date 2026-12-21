namespace backend.Domain.Constants;

// NOTE: When you change a value of some const you have to do 
// dotnet ef migrations add / dotnet ef database update

public static class MaxLengths
{
  public const int Url = 512;
  public const int Bio = 1000;
  public const int Phone = 30;

  public static class PentesterProfile
  {
    public const int FirstName = 100;
    public const int LastName = 100;
    public const int Nickname = 100;

    public static class Business
    {
      public const int Nip = 40;
      public const int Name = 512;
      public const int CompanyAddress = 400;
    }

    public static class PrivateData
    {
      public const int ResidentialAddress = 400;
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

  public static class Contracts
  {
    public const int Title = 256;
    public const int Description = 1500;
    public const int Status = 50;

    public static class ContractApplication
    {
      public const int Status = 50;
    }
  }
}
