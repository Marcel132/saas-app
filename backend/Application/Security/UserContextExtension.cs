using System.Security.Claims;

namespace backend.Application.Security;

public static class UserContextExtension
{

  /// <summary>
  /// Returns the authenticated user's ID.
  /// Throws <see cref="UnauthorizedAccessException"/> if the claim is missing.
  /// </summary>
  /// <param name="user">Authenticated user.</param>
  /// <returns>User identifier.</returns>
  /// <exception cref="UnauthorizedAccessException">
  /// Thrown when the NameIdentifier claim is missing.
  /// </exception>
  public static Guid GetUserId(this ClaimsPrincipal user)
  {
    var userClaim = user.FindFirstValue(ClaimTypes.NameIdentifier)
      ?? throw new UnauthorizedAccessException("User ID claim not found.");

    return Guid.Parse(userClaim);
  }

  /// <summary>
  /// Attempts to retrieve the authenticated user's ID.
  /// Returns <c>null</c> when the user is not authenticated or the claim is missing.
  /// </summary>
  /// <param name="user">Authenticated user.</param>
  /// <returns>User identifier or <c>null</c>.</returns>
  public static Guid? TryGetUserId(this ClaimsPrincipal user)
  {
    var userClaim =
        user.FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userClaim))
    {
      return null;
    }

    return Guid.Parse(userClaim);
  }

  public static string GetUserIp(this HttpContext ctx)
  {
    return ctx.Connection.RemoteIpAddress?.ToString()
      ?? "Unknown IP";
  }
  public static string GetUserAgent(this HttpContext ctx)
  {
    return ctx.Request.Headers.UserAgent.ToString() is { Length: > 0 } ua
      ? ua
      : "Unknown user-agent";
  }
}