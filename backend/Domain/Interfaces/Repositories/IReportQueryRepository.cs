using backend.Application.Features.Reports.Dto;

namespace backend.Domain.Interfaces.Repositories;

public interface IReportQueryRepository
{
  public Task<List<PentesterReportDto>> GetPentesterReportsAsync(Guid userId, CancellationToken ct);
  public Task<List<CompanyReportDto>> GetCompanyReportsAsync(Guid userId, CancellationToken ct);
  public Task<int> GetContractsRequestsCountAsync(long contractId, CancellationToken ct);
}