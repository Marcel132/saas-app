using System.Text.Json.Serialization;

namespace backend.Application.Features.Contracts.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContractOrderBy
{
  [JsonStringEnumMemberName("newest")]
  Newest,
  [JsonStringEnumMemberName("oldest")]
  Oldest,
  [JsonStringEnumMemberName("priceAsc")]
  PriceAsc,
  [JsonStringEnumMemberName("priceDesc")]
  PriceDesc
}