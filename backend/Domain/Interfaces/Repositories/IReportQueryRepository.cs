using backend.Api.Controllers.Reports.DTOs;

namespace backend.Domain.Interfaces.Repositories;

public interface IReportQueryRepository
{
  public Task<List<PentesterReportDto>> GetPentesterReportsAsync(Guid userId, CancellationToken ct);
  public Task<int> GetContractsRequestsCountAsync(long contractId, CancellationToken ct);
}