namespace backend.Domain.Constants;

public static class ContractConstraints
{
  public const int TitleMaxLength = 256;
  public const int DescriptionMaxLength = 1500;

  public const decimal MinPricePerReq = 1m;
  public const decimal MaxPricePerReq = 1_000_000;
  public const int MinRequests = 1;
  public const int MaxRequests = 10_000;
}