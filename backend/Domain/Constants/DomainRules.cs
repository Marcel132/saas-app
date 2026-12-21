namespace backend.Domain.Constants;

public static class DomainRules
{
  public static class Contract
  {
    public const decimal MinPricePerReq = 100m;
    public const decimal MaxPricePerReq = 1_000_000m;
    public const int MinRequests = 1;
    public const int MaxRequests = 30;
  }
  public static class ContractRequest
  {
    public const int MaxCredentialsPlainTextLength = 1000;
  }
}