using backend.Domain.Constants;
using static backend.Domain.Common.DomainNormalizer;

namespace backend.Domain.Entities;

public sealed class CompanyBillingData
{
  public string Nip { get; private set; } = string.Empty;
  public string Name { get; private set; } = string.Empty;
  public CompanyAddress Address { get; private set; } = null!;

  private CompanyBillingData() { } // EF Core

  public CompanyBillingData(string nip, string name, CompanyAddress address)
  {
    var normalizedNip = nip?.Replace("-", "").Replace(" ", "").Trim() ?? "";
    Nip = NormalizeRequired(normalizedNip, MaxLengths.Profile.Nip);
    Name = NormalizeRequired(name, MaxLengths.Profile.Company.BillingData.Name);
    Address = address ?? throw new BadRequestAppException();
  }
}