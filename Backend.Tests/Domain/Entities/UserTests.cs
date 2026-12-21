using backend.Domain.Entities;
using backend.Domain.Entities.Enum;
using backend.Domain.Entities.Records;

namespace Backend.Tests.Domain.Entities;


public sealed class UserTests
{

  private static readonly UserRecord DefaultRecord = new(
      NormalizedEmail: "pentester1@pentrax.pp",
      PasswordHash: "not-a-real-hash",
      Role: RoleType.Pentester
  );
  private static User CreateUser(RoleType role = RoleType.Pentester, string? normalizedEmail = null, string? passwordHash = null) => 
    new(DefaultRecord with { 
      Role = role, 
      NormalizedEmail = normalizedEmail ?? DefaultRecord.NormalizedEmail, 
      PasswordHash = passwordHash ?? DefaultRecord.PasswordHash
    });


  [TestCase(RoleType.Company)]
  [TestCase(RoleType.Pentester)]
  public void Constructor_ShouldInitializeDefaults_WhenRecordIsValid(RoleType role)
  {
    var before = DateTime.UtcNow;
    var user = CreateUser(role: role); 
    var after = DateTime.UtcNow;

    using (Assert.EnterMultipleScope())
    {
      Assert.That(user.Id, Is.Not.EqualTo(Guid.Empty));
      Assert.That(user.Email, Is.EqualTo(DefaultRecord.NormalizedEmail));
      Assert.That(user.PasswordHash, Is.EqualTo(DefaultRecord.PasswordHash));
      Assert.That(user.RoleType, Is.EqualTo(role));
      Assert.That(user.IsActive, Is.True);

      Assert.That(user.CreatedAt.Kind, Is.EqualTo(DateTimeKind.Utc));
      Assert.That(user.CreatedAt, Is.InRange(before, after));
      Assert.That(user.LastActivity, Is.Null);
      Assert.That(user.DeletedAt, Is.Null);

      Assert.That(user.IsEmailVerified, Is.False);
      Assert.That(user.FailedLoginAttempts, Is.Zero);
      Assert.That(user.LoginBlockedUntil, Is.Null);

      Assert.That(user.UserRoles, Is.Empty);
      Assert.That(user.UserPermissions, Is.Empty);
      Assert.That(user.UserConsents, Is.Empty);
      Assert.That(user.CompanyProfile, Is.Null);
      Assert.That(user.PentesterProfile, Is.Null);
    }
  }

  [Test]
  public void DeactivateAccount_ShouldSetIsActiveToFalse()
  {
    var user = CreateUser();
    user.DeactivateAccount();

    Assert.That(user.IsActive, Is.False);
  }

  [Test]    
  public void DeactivateAccount_ShouldRemainInactive_WhenAlreadyDeactivated()
  {
    var user = CreateUser();
    user.DeactivateAccount();

    Assert.DoesNotThrow(() => user.DeactivateAccount());
    Assert.That(user.IsActive, Is.False);
  }

  [Test]
  public void DeleteAccount_ShouldAnonymizeUserAndCloseOnlyActiveConsents()
  {
    var user = CreateUser();
    user.SetEmailAsVerified();
    user.RegisterFailedLoginAttempt(maxAttempts: 1, blockDuration: TimeSpan.FromMinutes(15));

    user.GrantConsent(ConsentType.TermsOfService, "2026-12-v1");
    user.GrantConsent(ConsentType.PrivacyPolicy, "2026-12-v1");
    user.GrantConsent(ConsentType.MarketingEmail, "2026-12-v1");
    user.GrantConsent(ConsentType.MarketingPhone, "2026-12-v1");

    user.RevokeConsent(ConsentType.MarketingPhone);
    var previouslyRevokedAt = user.UserConsents
      .Single(x => x.Type == ConsentType.MarketingPhone)
      .RevokedAt;

    Thread.Sleep(20);

    var before = DateTime.UtcNow;
    user.DeleteAccount();
    var after = DateTime.UtcNow;

    using (Assert.EnterMultipleScope())
    {
      Assert.That(user.IsActive, Is.False);
      Assert.That(user.DeletedAt, Is.Not.Null);
      Assert.That(user.DeletedAt, Is.InRange(before, after));
      Assert.That(user.DeletedAt!.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
      Assert.That(user.Email, Is.EqualTo($"deleted_{user.Id}@local"));
      Assert.That(user.PasswordHash, Is.Empty);
      Assert.That(user.IsEmailVerified, Is.False);
      Assert.That(user.LoginBlockedUntil, Is.Null);
      Assert.That(user.FailedLoginAttempts, Is.Zero);
      Assert.That(user.LastActivity, Is.InRange(before, after));

      Assert.That(user.UserConsents, Has.Count.EqualTo(4));

      var closedByDelete = user.UserConsents
        .Where(x => x.Type != ConsentType.MarketingPhone);

      foreach (var consent in closedByDelete)
      {
        Assert.That(consent.RevokedAt, Is.Not.Null);
        Assert.That(consent.RevokedAt, Is.InRange(before, after));
        Assert.That(consent.RevokedAt!.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
      }

      var alreadyRevoked = user.UserConsents
        .Single(x => x.Type == ConsentType.MarketingPhone);
      Assert.That(alreadyRevoked.RevokedAt, Is.EqualTo(previouslyRevokedAt));
    }
  }

  [Test]
  public void DeleteAccount_ShouldAnonymizePentesterProfile_WhenProfileExists()
  {
    var user = CreateUser(role: RoleType.Pentester);

    user.CreatePentesterProfile(new PentesterProfileRecord(
      FirstName: "Jan",
      LastName: "Kowalski",
      Nickname: "jkowalski",
      Phone: "+48123456789",
      Bio: "Bio testowe",
      GithubUrl: "https://github.com/test",
      LinkedinUrl: "https://linkedin.com/in/test",
      WebsiteUrl: "https://example.com",
      BusinessData: null,
      PrivateData: null,
      Certificates: [],
      Experience: ExperienceLevel.Mid
    ));

    user.DeleteAccount();

    using (Assert.EnterMultipleScope())
    {
      Assert.That(user.PentesterProfile, Is.Not.Null);
      Assert.That(user.PentesterProfile!.FirstName, Is.Empty);
      Assert.That(user.PentesterProfile.LastName, Is.Empty);
      Assert.That(user.PentesterProfile.Nickname, Is.EqualTo($"deleted_{user.Id:N}"));
      Assert.That(user.PentesterProfile.Phone, Is.Empty);
      Assert.That(user.PentesterProfile.Bio, Is.Null);
      Assert.That(user.PentesterProfile.GithubUrl, Is.Null);
      Assert.That(user.PentesterProfile.LinkedinUrl, Is.Null);
      Assert.That(user.PentesterProfile.WebsiteUrl, Is.Null);
      Assert.That(user.PentesterProfile.Business, Is.Null);
      Assert.That(user.PentesterProfile.PrivateData, Is.Null);
      Assert.That(user.PentesterProfile.Certificates, Is.Empty);
      Assert.That(user.PentesterProfile.Specializations, Is.Empty);
    }
  }

  [Test]
  public void DeleteAccount_ShouldAnonymizeCompanyProfile_WhenProfileExists()
  {
    var user = CreateUser(role: RoleType.Company);

    user.CreateCompanyProfile(new CompanyProfileRecord(
      Nip: "1010101010",
      Name: "Pentrax Sp.Zoo",
      Phone: "+48 12 345 67 89",
      Country: "Poland",
      City: "Testowe miasto",
      Street: "ul. Penetracyjna",
      PostalCode: "01-000",
      Bio: "Testowe bio",
      WebsiteUrl: "[https://pentrax.example](https://pentrax.example)"
    ));

    user.DeleteAccount();

    var profile = user.CompanyProfile;

    using (Assert.EnterMultipleScope())
    {
      Assert.That(profile, Is.Not.Null);
      Assert.That(profile!.Nip, Is.EqualTo($"del_{user.Id:N}"[..20]));
      Assert.That(profile.Name, Is.Empty);
      Assert.That(profile.Phone, Is.Empty);
      Assert.That(profile.Country, Is.Empty);
      Assert.That(profile.City, Is.Empty);
      Assert.That(profile.Street, Is.Empty);
      Assert.That(profile.PostalCode, Is.Empty);
      Assert.That(profile.Bio, Is.Null);
      Assert.That(profile.WebsiteUrl, Is.Null);
    }

  }
}