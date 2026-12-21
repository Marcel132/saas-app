namespace backend.Domain.Interfaces.Repositories;

public interface IRequestQueryRepository
{
  public Task<int> GetContractsRequestsCountAsync(long contractId, CancellationToken ct);
}