using backend.Domain.Constants;

namespace backend.Domain.Entities;

public class Session
{
  public long Id { get; private set; }
  public Guid UserId { get; private set; }
  public string RefreshTokenHash { get; private set; } = string.Empty;
  public DateTime CreatedAt { get; private set; }
  public DateTime ExpiresAt { get; private set; }
  public string IpAddress { get; private set; } = string.Empty;
  public string UserAgent { get; private set; } = string.Empty;
  public bool Revoked { get; private set; }
  public bool Used { get; private set; }
  public long? ReplacedByTokenId { get; private set; }

  private Session() { }

  public User User { get; private set; } = null!;

  public static Session Create(
    Guid userId,
    string refreshTokenHash,
    string userAgent,
    string ipAddress)
  {
    if (userId == Guid.Empty || string.IsNullOrWhiteSpace(refreshTokenHash))
      throw new BadRequestAppException();

    if (refreshTokenHash.Length > MaxLengths.Session.RefreshTokenHash)
      throw new BadRequestAppException();

    var normalizedAgent = string.IsNullOrWhiteSpace(userAgent) ? "unknown" : userAgent.Trim();
    if (normalizedAgent.Length > MaxLengths.Session.UserAgent)
      normalizedAgent = normalizedAgent[..MaxLengths.Session.UserAgent];

    var normalizedIp = string.IsNullOrWhiteSpace(ipAddress) ? "unknown" : ipAddress.Trim();
    
    if (normalizedIp.Length > MaxLengths.Session.IpAddress)
      normalizedIp = normalizedIp[..MaxLengths.Session.IpAddress];

    return new Session
    {
      UserId = userId,
      RefreshTokenHash = refreshTokenHash,
      Revoked = false,
      Used = false,
      CreatedAt = DateTime.UtcNow,
      ExpiresAt = DateTime.UtcNow.AddDays(7),
      IpAddress = normalizedIp,
      UserAgent = normalizedAgent,
    };
  }

  public void RevokeSession(long? replacedByTokenId)
  {
    Revoked = true;
    Used = true;
    if (replacedByTokenId.HasValue && ReplacedByTokenId is null)
      ReplaceByTokenId(replacedByTokenId.Value);
  }

  public void ReplaceByTokenId(long sessionId)
  {
    if (sessionId <= 0)
      throw new ValueOutOfRangeAppException();

    if (ReplacedByTokenId != null)
      throw new InvalidOperationAppException();

    ReplacedByTokenId = sessionId;
  }

  internal void SetExpiresAtForTest(DateTime expiresAt)
  {
    ExpiresAt = expiresAt;
  }
}