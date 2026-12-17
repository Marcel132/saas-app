using backend.Application.Abstractions.Pagination;
using backend.Application.Features.Contracts.Dto;
using backend.Application.Features.Contracts.Queries;

namespace backend.Domain.Interfaces.Repositories;

public interface IContractQueryRepository
{
  public Task<PagedResponse<PublicContractDto>> GetPublicContractsAsync(PublicContractQueryParams queryParams, CancellationToken ct);
  public Task<PagedResponse<OpenContractDto>> GetOpenContractsAsync(Guid userId, OpenContractQueryParams queryParams, CancellationToken ct);
  public Task<PagedResponse<CompanyContractDto>> GetCompanyContractsAsync(Guid userId, CompanyContractQueryParams queryParams, CancellationToken ct);
  public Task<ContractDetailsDto?> GetContractDetailsAsync(long contractId, Guid? userId, CancellationToken ct);
  public Task<List<ContractApplicationDto>> GetContractApplicationsAsync(long contractId, CancellationToken ct);

}