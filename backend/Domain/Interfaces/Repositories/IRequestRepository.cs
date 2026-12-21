using backend.Domain.Entities;

namespace backend.Domain.Interfaces.Repositories;
public interface IRequestRepository
{
  public Task CreateRequestAsync(ContractRequest request, CancellationToken ct);
}