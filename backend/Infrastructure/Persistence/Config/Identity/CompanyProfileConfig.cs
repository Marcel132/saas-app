using backend.Domain.Constants;
using backend.Domain.Entities;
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
      .HasMaxLength(MaxLengths.Profile.Nip)
      .IsRequired();

    builder.Property(x => x.Name)
      .HasColumnName("name")
      .HasMaxLength(MaxLengths.Profile.Company.Name)
      .IsRequired();
      
     builder.Property(x => x.Phone)
      .HasColumnName("phone")
      .HasMaxLength(MaxLengths.Profile.Phone)
      .IsRequired();
    
    builder.Property(x => x.Country)
      .HasColumnName("country")
      .HasMaxLength(MaxLengths.Profile.Company.Country)
      .IsRequired();
    
    builder.Property(x => x.City)
      .HasColumnName("city")
      .HasMaxLength(MaxLengths.Profile.Company.City)
      .IsRequired();
    
    builder.Property(x => x.Street)
      .HasColumnName("street")
      .HasMaxLength(MaxLengths.Profile.Company.Street)
      .IsRequired();

    builder.Property(x => x.PostalCode)
      .HasColumnName("postal_code")
      .HasMaxLength(MaxLengths.Profile.Company.PostalCode)
      .IsRequired();

    builder.Property(x => x.Bio)
      .HasColumnName("bio")
      .HasMaxLength(MaxLengths.Profile.Bio);

    builder.Property(x => x.WebsiteUrl)
      .HasColumnName("website_url")
      .HasMaxLength(MaxLengths.Profile.Url);
  
    builder.HasIndex(x => x.Nip)
      .IsUnique();

    builder.HasIndex(x => x.Name);
  }
}