namespace backend.Api.Auth;

public class AuthCookiesOptions
{
  public int AuthTokenLifetimeInMinutes { get; set; } = 15;
  public int RefreshTokenLifetimeInDays { get; set; } = 7;
}