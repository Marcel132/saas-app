using backend.Domain.Constants;
using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class UserConsentConfig : IEntityTypeConfiguration<UserConsent>
{
  public void Configure(EntityTypeBuilder<UserConsent> builder)
  {
    builder.ToTable("user_consents", DbSchemas.Audit);
    builder.HasKey(x => x.Id);
    

    builder.Property(x => x.Id)
      .HasColumnName("id")
      .ValueGeneratedNever()
      .IsRequired();

    builder.Property(x => x.UserId)
      .HasColumnName("user_id")
      .IsRequired();

    builder.Property(x => x.Type)
      .HasConversion<string>()
      .HasColumnName("type")
      .HasMaxLength(MaxLengths.UserConsent.Type)
      .IsRequired();

    builder.Property(x => x.DocumentVersion)
      .HasColumnName("document_version")
      .HasMaxLength(MaxLengths.UserConsent.DocumentVersion)
      .IsRequired();

    builder.Property(x => x.GrantedAt)
      .HasColumnName("granted_at")
      .IsRequired();

    builder.Property(x => x.RevokedAt)
      .HasColumnName("revoked_at");

    builder.HasIndex(x => new { x.UserId, x.Type, x.DocumentVersion })
      .IsUnique()
      .HasFilter("revoked_at IS NULL");
    
    builder.HasIndex(x => x.UserId);

    builder
      .HasOne<User>()
      .WithMany(x => x.UserConsents)
      .HasForeignKey(x => x.UserId)
      .OnDelete(DeleteBehavior.Restrict);
  
  }
}