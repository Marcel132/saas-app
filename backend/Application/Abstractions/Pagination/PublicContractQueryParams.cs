using backend.Application.Abstractions.Pagination.Enum;

namespace backend.Application.Abstractions.Pagination;

public sealed record PublicContractQueryParams : BaseQueryParams
{
  public ContractOrderBy OrderBy { get; init; } = ContractOrderBy.Newest;
}