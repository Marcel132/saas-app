using backend.Application.Abstractions.Pagination;
using backend.Application.Features.Contracts.Enums;

namespace backend.Application.Features.Contracts.Queries;

public sealed record OpenContractQueryParams : BaseQueryParams
{
  public ContractOrderBy OrderBy { get; init; } = ContractOrderBy.Newest;
}