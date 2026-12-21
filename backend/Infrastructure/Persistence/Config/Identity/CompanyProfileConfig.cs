using backend.Domain.Entities;
using MaxValues = backend.Domain.Constants.CompanyProfileMaxLengths;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class CompanyProfileConfig : IEntityTypeConfiguration<CompanyProfile>
{
  public void Configure(EntityTypeBuilder<CompanyProfile> builder)
  {
    builder.ToTable("profile_companies");
    builder.HasKey(x => x.UserId);

    builder.Property(x => x.UserId)
      .HasColumnName("user_id")
      .IsRequired();
    
    builder.Property(x => x.Nip)
      .HasColumnName("nip")
      .HasMaxLength(MaxValues.Nip)
      .IsRequired();

    builder.Property(x => x.Name)
      .HasColumnName("name")
      .HasMaxLength(MaxValues.Name)
      .IsRequired();
      
     builder.Property(x => x.Phone)
      .HasColumnName("phone")
      .HasMaxLength(MaxValues.Phone)
      .IsRequired();
    
    builder.Property(x => x.Country)
      .HasColumnName("country")
      .HasMaxLength(MaxValues.Country)
      .IsRequired();
    
    builder.Property(x => x.City)
      .HasColumnName("city")
      .HasMaxLength(MaxValues.City)
      .IsRequired();
    
    builder.Property(x => x.Street)
      .HasColumnName("street")
      .HasMaxLength(MaxValues.Street)
      .IsRequired();

    builder.Property(x => x.PostalCode)
      .HasColumnName("postal_code")
      .HasMaxLength(MaxValues.PostalCode)
      .IsRequired();

    builder.Property(x => x.Bio)
      .HasColumnName("bio")
      .HasMaxLength(MaxValues.Bio);

    builder.Property(x => x.WebsiteUrl)
      .HasColumnName("website_url")
      .HasMaxLength(MaxValues.WebsiteUrl);
  
    builder.HasIndex(x => x.Nip)
      .IsUnique();

    builder.HasIndex(x => x.Name);
  }
}