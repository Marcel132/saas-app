using backend.Domain.Constants;
using backend.Domain.Entities.Enum;

namespace backend.Domain.Entities;

public class UserConsent
{
  public Guid Id { get; private set; }
  public Guid UserId { get; private set; }
  public ConsentType Type { get; private set; }
  public string DocumentVersion { get; private set; } = string.Empty;
  public DateTime GrantedAt { get; private set; }
  public DateTime? RevokedAt { get; private set; }

  public bool IsRevocable => Type is not (
    ConsentType.TermsOfService or
    ConsentType.PrivacyPolicy
  );

  private UserConsent() { } // EF

  public UserConsent(Guid userId, ConsentType type, string docVersion)
  {
    if (userId == Guid.Empty)
      throw new BadRequestAppException("User Id cannot be empty");

    if (!System.Enum.IsDefined(type))
      throw new BadRequestAppException("Value is not defined in enum");

    if (string.IsNullOrWhiteSpace(docVersion))
      throw new BadRequestAppException("Version of document is required");

    var normalizedVersion = docVersion.Trim();

    if (normalizedVersion.Length > MaxLengths.UserConsent.DocumentVersion)
      throw new BadRequestAppException($"Version cannot be longer than {MaxLengths.UserConsent.DocumentVersion} ");

    Id = Guid.NewGuid();
    UserId = userId;
    Type = type;
    DocumentVersion = normalizedVersion;
    GrantedAt = DateTime.UtcNow;
  }

  public void Revoke()
  {
    if (!IsRevocable)
      throw new BadRequestAppException("Cannot revoke this consent");

    if (RevokedAt is not null)
      return;

    RevokedAt = DateTime.UtcNow;
  }

  internal void CloseOnAccountDeletion()
  {
    if (RevokedAt is not null)
      return;

    RevokedAt = DateTime.UtcNow;
  }
}