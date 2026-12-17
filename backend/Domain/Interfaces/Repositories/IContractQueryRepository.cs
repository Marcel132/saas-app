using backend.Application.Abstractions.Pagination;
using backend.Application.Features.Contracts.Dto;

namespace backend.Domain.Interfaces.Repositories;

public interface IContractQueryRepository
{
  public Task<PagedResponse<PublicContractDto>> GetPublicContractsAsync(QueryParams queryParams, CancellationToken ct);
  public Task<PagedResponse<OpenContractDto>> GetOpenContractsAsync(Guid userId, QueryParams queryParams, CancellationToken ct);
  public Task<PagedResponse<CompanyContractDto>> GetCompanyContractsAsync(Guid userId, QueryParams queryParams, CancellationToken ct);
  public Task<ContractDetailsDto?> GetContractDetailsAsync(long contractId, Guid? userId, CancellationToken ct);
  public Task<List<ContractApplicationDto>> GetContractApplicationsAsync(long contractId, CancellationToken ct);

}