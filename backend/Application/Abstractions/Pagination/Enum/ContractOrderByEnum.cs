using System.Text.Json.Serialization;

namespace backend.Application.Abstractions.Pagination.Enum;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContractOrderBy
{
  [JsonStringEnumMemberName("newest")]
  Newest,
  [JsonStringEnumMemberName("priceAsc")]
  PriceAsc,
  [JsonStringEnumMemberName("priceDesc")]
  PriceDesc
}