using backend.Domain.Constants;
using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class PermissionConfig : IEntityTypeConfiguration<Permission>
{
  public void Configure(EntityTypeBuilder<Permission> builder)
  {
    builder.ToTable("permissions", DbSchemas.Access);
    builder.HasKey(x => x.Id);

    builder.Property(x => x.Id)
      .HasColumnName("id")
      .ValueGeneratedNever()
      .IsRequired();

    builder.Property(x => x.Resource)
      .HasColumnName("resource")
      .HasMaxLength(MaxLengths.Permission.Resource)
      .IsRequired();

    builder.Property(x => x.Action)
      .HasColumnName("action")
      .HasMaxLength(MaxLengths.Permission.Action)
      .IsRequired();

    builder.Property(x => x.Code)
      .HasColumnName("code")
      .HasMaxLength(MaxLengths.Permission.Code)
      .IsRequired();

    builder.Property(x => x.Description)
      .HasColumnName("description")
      .HasMaxLength(MaxLengths.Permission.Description)
      .IsRequired();

    builder.Property(x => x.IsActive)
      .HasColumnName("is_active")
      .IsRequired();

    builder.Property(x => x.CreatedAt)
      .HasColumnName("created_at")
      .IsRequired();

    builder.HasIndex(x => x.Code)
        .IsUnique();
  }
}