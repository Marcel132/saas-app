using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;
using backend.Application.Abstractions.Pagination;

namespace backend.Application.Features.Contracts.Queries;

public sealed record GetCompanyContractsQuery(
  Guid UserId,
  CompanyContractQueryParams QueryParams
) : IQuery<PagedResponse<CompanyContractDto>>;