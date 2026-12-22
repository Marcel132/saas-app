using backend.Domain.Constants;
using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class SessionConfig : IEntityTypeConfiguration<Session>
{
  public void Configure(EntityTypeBuilder<Session> builder)
  {
    builder.ToTable("sessions", DbSchemas.Identity);
    builder.HasKey(x => x.Id);

    builder.Property(x => x.Id)
      .HasColumnName("id");

    builder.Property(x => x.UserId)
      .HasColumnName("user_id")
      .IsRequired();
    
    builder.Property(x => x.RefreshTokenHash)
      .HasColumnName("refresh_token_hash")
      .HasMaxLength(MaxLengths.Session.RefreshTokenHash)
      .IsRequired();

    builder.Property(x => x.CreatedAt)
      .HasColumnName("created_at")
      .IsRequired();

    builder.Property(x => x.ExpiresAt)
      .HasColumnName("expires_at")
      .IsRequired();

    builder.Property(x => x.Revoked)
      .HasColumnName("revoked")
      .IsRequired();

    builder.Property(x => x.Used)
      .HasColumnName("used")
      .IsRequired();

    builder.Property(x => x.ReplacedByTokenId)
      .HasColumnName("replaced_by_token_id");

    builder.Property(x => x.IpAddress)
      .HasColumnName("ip_address")
      .HasMaxLength(MaxLengths.Session.IpAddress)
      .IsRequired();

    builder.Property(x => x.UserAgent)
      .HasColumnName("user_agent")
      .HasMaxLength(MaxLengths.Session.UserAgent)
      .IsRequired();

    builder.HasIndex(x => x.UserId);
    builder.HasIndex(x => x.RefreshTokenHash)
      .IsUnique();

    builder
      .HasOne(s => s.User)
      .WithMany()
      .HasForeignKey(s => s.UserId)
      .OnDelete(DeleteBehavior.NoAction);

  }
}