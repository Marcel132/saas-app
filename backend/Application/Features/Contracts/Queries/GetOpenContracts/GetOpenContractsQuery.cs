using backend.Application.Abstractions.Pagination;
using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;

namespace backend.Application.Features.Contracts.Queries;

public sealed record GetOpenContractsQuery(
  Guid UserId,
  OpenContractQueryParams QueryParams
) : IQuery<PagedResponse<OpenContractDto>>;