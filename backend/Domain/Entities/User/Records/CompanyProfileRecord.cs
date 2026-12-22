namespace backend.Domain.Entities.Records;

public record CompanyProfileRecord(
  string PublicName,
  string? Phone,
  string? Bio,
  string? WebsiteUrl,
  CompanyBillingData? BillingData
);