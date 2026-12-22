using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class UserConfig : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.ToTable("users", DbSchemas.Identity);
    builder.HasKey(x => x.Id);

    builder.Property(x => x.Id)
      .HasColumnName("id")
      .IsRequired();

    builder.Property(x => x.Email)
      .HasMaxLength(256)
      .HasColumnName("email")
      .IsRequired();

    builder.Property(x => x.PasswordHash)
      .HasColumnName("password_hash")
      .IsRequired();

    builder.Property(x => x.RoleType)
      .HasConversion<string>()
      .HasColumnName("role")
      .HasMaxLength(32)
      .IsRequired();

    builder.Property(x => x.IsActive)
      .HasColumnName("is_active")
      .IsRequired();

    builder.Property(x => x.CreatedAt)
      .HasColumnName("created_at")
      .IsRequired();

    builder.Property(x => x.LastActivity)
      .HasColumnName("last_activity");

    builder.Property(x => x.DeletedAt)
      .HasColumnName("deleted_at");

    builder.Property(x => x.IsEmailVerified)
      .HasColumnName("is_email_verified");

    builder.Property(x => x.FailedLoginAttempts)
      .HasDefaultValue(0)
      .HasColumnName("failed_login_attempts")
      .IsRequired();

    builder.Property(x => x.LoginBlockedUntil)
      .HasColumnName("login_blocked_until");

    builder.HasIndex(x => x.Email)
      .IsUnique();

    builder.Navigation(x => x.UserRoles)
      .UsePropertyAccessMode(PropertyAccessMode.Field);

    builder.Navigation(x => x.UserPermissions)
      .UsePropertyAccessMode(PropertyAccessMode.Field);
    
    builder.Navigation(x => x.UserConsents)
      .UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}