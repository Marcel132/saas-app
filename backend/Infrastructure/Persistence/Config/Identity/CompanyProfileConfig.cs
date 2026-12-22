using backend.Domain.Constants;
using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infrastructure.Persistence.Config;

public class CompanyProfileConfig : IEntityTypeConfiguration<CompanyProfile>
{
  public void Configure(EntityTypeBuilder<CompanyProfile> builder)
  {
    builder.ToTable("profile_companies", DbSchemas.Identity, t =>
    {
      t.HasCheckConstraint(
        "ck_profile_companies_billing_all_or_none",
        """
        (nip IS NULL AND name IS NULL AND country_code IS NULL AND city IS NULL AND postal_code IS NULL AND street IS NULL)
        OR
        (nip IS NOT NULL AND name IS NOT NULL AND country_code IS NOT NULL AND city IS NOT NULL AND postal_code IS NOT NULL AND street IS NOT NULL)
        """
      );
    });
    builder.HasKey(x => x.UserId);

    builder.Property(x => x.UserId)
      .HasColumnName("user_id")
      .IsRequired();

    builder.Property(x => x.PublicName)
      .HasColumnName("public_name")
      .HasMaxLength(MaxLengths.Profile.Company.PublicName)
      .IsRequired();
    
    builder.Property(x => x.Phone)
      .HasColumnName("phone")
      .HasMaxLength(MaxLengths.Profile.Phone);

    builder.Property(x => x.Bio)
      .HasColumnName("bio")
      .HasMaxLength(MaxLengths.Profile.Bio);

    builder.Property(x => x.WebsiteUrl)
      .HasColumnName("website_url")
      .HasMaxLength(MaxLengths.Profile.Url);
    
    builder.OwnsOne(x => x.BillingData, b =>
    {
      b.Property(x => x.Nip)
        .HasColumnName("billing_nip")
        .HasMaxLength(MaxLengths.Profile.Nip)
        .IsRequired();
      
      b.Property(x => x.Name)
        .HasColumnName("billing_name")
        .HasMaxLength(MaxLengths.Profile.Company.BillingData.Name)
        .IsRequired();

      b.HasIndex(x => x.Nip)
        .IsUnique();

      b.OwnsOne(b => b.Address, x =>
      {
        x.Property(x => x.CountryCode)
          .HasColumnName("country_code")
          .HasMaxLength(MaxLengths.Profile.Company.BillingData.Address.CountryCode)
          .IsRequired();

        x.Property(x => x.City)
          .HasColumnName("city")
          .HasMaxLength(MaxLengths.Profile.Company.BillingData.Address.City)
          .IsRequired();

        x.Property(x => x.PostalCode)
          .HasColumnName("postal_code")
          .HasMaxLength(MaxLengths.Profile.Company.BillingData.Address.PostalCode)
          .IsRequired();

        x.Property(x => x.Street)
          .HasColumnName("street")
          .HasMaxLength(MaxLengths.Profile.Company.BillingData.Address.Street)
          .IsRequired();
      });
    });

    builder
      .HasIndex(x => x.PublicName)
      .IsUnique();
  }
}