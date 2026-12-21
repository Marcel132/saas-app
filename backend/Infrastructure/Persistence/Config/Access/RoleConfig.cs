using backend.Domain.Constants;
using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class RoleConfig : IEntityTypeConfiguration<Role>
{
  public void Configure(EntityTypeBuilder<Role> builder)
  {
    builder.ToTable("roles", DbSchemas.Access);
    builder.HasKey(x => x.Id);

  
    builder.Property(x => x.Id)
      .HasColumnName("id")
      .ValueGeneratedNever()
      .IsRequired();

    builder.Property(x => x.Code)
      .HasColumnName("code")
      .HasMaxLength(MaxLengths.Role.Code)
      .IsRequired();

    builder.Property(x => x.Name)
      .HasColumnName("name")
      .HasMaxLength(MaxLengths.Role.Name)
      .IsRequired();

    builder.Property(x => x.IsActive)
      .HasColumnName("is_active")
      .IsRequired();

    builder.HasIndex(x => x.Code)
      .IsUnique();
  }
}