namespace backend.Application.Services;

public static class AuthCookies
{
  private const string AuthTokenName = "AuthToken";
  private const string RefreshTokenName = "RefreshToken";
  private const string HasSessionCookieName = "HasSession";
  private const string AuthTokenPath = "/";
  private const string RefreshTokenPath = "/api/v1/auth";
  private const string HasSessionPath = "/";
  private const int JwtTokenExpiresMinutes = 15; 
  private const int RefreshTokenExpiresDays = 7;

  public static string? GetRefreshToken(HttpRequest req)
    => req.Cookies[RefreshTokenName];

  private static bool IsHttps(HttpResponse res)
    => res.HttpContext.Request.IsHttps;

  private static CookieOptions CreateAuthCookieOptions(bool httpOnly, bool isHttps, string path, string? domain = null, TimeSpan? lifetime = null)
  {
    var options = new CookieOptions
    {
      HttpOnly = httpOnly,
      IsEssential = true,
      Secure = isHttps,
      SameSite = SameSiteMode.Lax,
      Path = path,
      Domain = domain,
    };

    if (lifetime.HasValue)
    {
      options.Expires = DateTimeOffset.UtcNow.Add(lifetime.Value);
      options.MaxAge = lifetime.Value;
    }

    return options;
  }
  
  public static void SetAuthCookie(HttpResponse response, string? refreshToken, string? authToken)
  {
    if (string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(authToken))
      throw new TokenNotFoundAppException();

    response.Cookies.Append(
      key: AuthTokenName,
      value: authToken,
      options: CreateAuthCookieOptions(
        httpOnly: true,
        isHttps: IsHttps(response),
        path: AuthTokenPath,
        domain: null,
        lifetime: TimeSpan.FromMinutes(JwtTokenExpiresMinutes)
      )
    );

    response.Cookies.Append(
      key: RefreshTokenName,
      value: refreshToken,
      options: CreateAuthCookieOptions(
        httpOnly: true,
        isHttps: IsHttps(response),
        path: RefreshTokenPath,
        domain: null,
        lifetime: TimeSpan.FromDays(RefreshTokenExpiresDays)
      )
    );

    // Cookies with HttpOnly=False to avoid empty requests to backend
    response.Cookies.Append(
      key: HasSessionCookieName,
      value: "1",
      options: CreateAuthCookieOptions(
        httpOnly: false,
        isHttps: IsHttps(response),
        path: HasSessionPath,
        domain: null,
        lifetime: TimeSpan.FromDays(RefreshTokenExpiresDays)
      )
    );
  }

  public static void ClearAuthCookie(HttpResponse response)
  {
    response.Cookies.Delete(
      AuthTokenName,
      options: CreateAuthCookieOptions(
        httpOnly: true,
        isHttps: IsHttps(response),
        path: AuthTokenPath
      )
    );
    response.Cookies.Delete(
      RefreshTokenName,
      options: CreateAuthCookieOptions(
        httpOnly: true,
        isHttps: IsHttps(response),
        path: RefreshTokenPath
      )
    );
    response.Cookies.Delete(
      HasSessionCookieName,
      options: CreateAuthCookieOptions(
        httpOnly: false,
        isHttps: IsHttps(response),
        path: HasSessionPath
      )
    );
  }
}