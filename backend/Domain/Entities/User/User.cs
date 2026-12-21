using backend.Domain.Entities.Records;
using backend.Domain.Entities.Enum;

namespace backend.Domain.Entities;

public class User
{
  public Guid Id { get; private set; }
  public string Email { get; private set; } = string.Empty;
  public string PasswordHash { get; private set; } = string.Empty;
  public RoleType RoleType { get; private set; }
  public bool IsActive { get; private set; }

  public DateTime CreatedAt { get; private set; }
  public DateTime? LastActivity { get; private set; }
  public DateTime? DeletedAt { get; private set; }

  public bool IsEmailVerified { get; private set; }
  
  public int FailedLoginAttempts { get; private set; }
  public DateTime? LoginBlockedUntil { get; private set; }

  private User() { } // EF

  public CompanyProfile? CompanyProfile { get; private set; }
  public PentesterProfile? PentesterProfile { get; private set; }

  private readonly List<UserRole> _userRoles = [];
  private readonly List<UserPermission> _userPermissions = [];
  private readonly List<UserConsent> _userConsents = [];

  public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();
  public IReadOnlyCollection<UserPermission> UserPermissions => _userPermissions.AsReadOnly();
  public IReadOnlyCollection<UserConsent> UserConsents => _userConsents.AsReadOnly();

  public User(UserRecord data)
  {
    Id = Guid.NewGuid();
    Email = data.NormalizedEmail;
    PasswordHash = data.PasswordHash;
    RoleType = data.Role;
    IsActive = true;
    CreatedAt = DateTime.UtcNow;
  }

  public void CreateCompanyProfile(CompanyProfileRecord data)
  {
    if (RoleType != RoleType.Company)
      throw new InvalidOperationAppException();
    
    if(CompanyProfile is not null)
      throw new InvalidOperationAppException();

    CompanyProfile = new CompanyProfile(Id,data);
  }

  public void CreatePentesterProfile(PentesterProfileRecord data)
  {
    if (RoleType != RoleType.Pentester)
      throw new InvalidOperationAppException();
    
    if(PentesterProfile is not null)
      throw new InvalidOperationAppException();

    PentesterProfile = new PentesterProfile(Id, data);
  }

  public void UpdatePentesterProfile(
    string? firstName,
    string? lastName,
    string? nickname,
    string? phone,
    string? bio,
    string? githubUrl,
    string? linkedinUrl,
    string? websiteUrl)
  {
    if (PentesterProfile is null)
      throw new InvalidOperationAppException();

    PentesterProfile.UpdateProfile(
      firstName, lastName, nickname, phone, bio, githubUrl, linkedinUrl, websiteUrl
    );
  }

  public void UpdateCompanyProfile(
    string? name,
    string? phone,
    string? country,
    string? city,
    string? street,
    string? postalCode,
    string? bio,
    string? websiteUrl)
  {
    if (CompanyProfile is null)
      throw new InvalidOperationAppException();

    CompanyProfile.UpdateProfile(
      name, phone, country, city, street, postalCode, bio, websiteUrl
    );
  }

  public void AddPentesterSpecializations(params IEnumerable<Specialization> specs)
  {
    if (PentesterProfile is null)
      throw new InvalidOperationAppException();

    foreach (var spec in specs)
      PentesterProfile.AddSpecialization(spec);
  }
  public void ClearPentesterSpecialization(Specialization spec)
  {
    if (PentesterProfile is null)
      throw new InvalidOperationAppException();

    PentesterProfile.ClearSpecialization(spec);
  }
  public void ClearAllPentesterSpecializations()
  {
    if (PentesterProfile is null)
      throw new InvalidOperationAppException();

    PentesterProfile.ClearAllSpecializations();
  }

  public bool CanLogin()
  {
    if(!IsActive) return false;

    var now = DateTime.UtcNow;

    if (LoginBlockedUntil is not null && LoginBlockedUntil <= now)  
      ResetFailedLoginAttempts();
    
    return LoginBlockedUntil is null;
  }
  public void RegisterFailedLoginAttempt(int maxAttempts, TimeSpan blockDuration)
  {
    FailedLoginAttempts++;

    if (FailedLoginAttempts >= maxAttempts)
    {
      LoginBlockedUntil = DateTime.UtcNow.Add(blockDuration);
    }
  }
  public void ResetFailedLoginAttempts()
  {
    FailedLoginAttempts = 0;
    LoginBlockedUntil = null;
  }

  public void DeactivateAccount() => IsActive = false;
  public void DeleteAccount()
  {
    if (DeletedAt is not null)
      return;

    DeactivateAccount();
    DeletedAt = DateTime.UtcNow;
    Email = $"deleted_{Id}@local";
    PasswordHash = string.Empty;
    IsEmailVerified = false;
    FailedLoginAttempts = 0;
    LoginBlockedUntil = null;

    foreach (var consent in _userConsents.Where(x => x.RevokedAt is null))
      consent.CloseOnAccountDeletion();

    SetNewActivity();
    CompanyProfile?.Anonymize();
    PentesterProfile?.Anonymize();
  }

  public void AddRole(Guid roleId)
  {
    if (_userRoles.Any(x => x.RoleId == roleId))
      return;

    _userRoles.Add(new UserRole(Id, roleId));
  }
  public void RemoveRole(Guid roleId) => _userRoles.RemoveAll(x => x.RoleId == roleId);
  
  public void AddPermission(Guid permissionId)
  {
    if (_userPermissions.Any(x => x.PermissionId == permissionId))
      return;

    _userPermissions.Add(
        new UserPermission(Id, permissionId)
    );
  }
  public void RemovePermission(Guid permissionId) => _userPermissions.RemoveAll(x => x.PermissionId == permissionId);

  public void SetNewActivity(TimeSpan? minInterval = null)
  {
    var now = DateTime.UtcNow;

    if (minInterval is not null &&
      LastActivity is not null &&
      now - LastActivity.Value < minInterval.Value)
    return;

    LastActivity = now;
  }
  public void SetEmailAsVerified() => IsEmailVerified = true;

  public void GrantConsent(ConsentType type, string documentVersion)
  {
    if (string.IsNullOrWhiteSpace(documentVersion))
      throw new BadRequestAppException();

    var normalizedVersion = documentVersion.Trim();

    if (_userConsents.Any(x =>
      x.Type == type &&
      x.DocumentVersion == normalizedVersion &&
      x.RevokedAt is null))
    return;

    _userConsents.Add(new UserConsent(Id, type, normalizedVersion));
  }

  public void RevokeConsent(ConsentType type)
  {
    foreach (var consent in _userConsents.Where(x => x.Type == type && x.RevokedAt is null))
      consent.Revoke();
  }
  
}