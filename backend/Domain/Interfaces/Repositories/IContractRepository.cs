using backend.Domain.Entities;

namespace backend.Domain.Interfaces.Repositories;

public interface IContractRepository
{
  public Task<Contract?> GetContractByIdAsync(long contractId, CancellationToken ct);
  public Task<ContractAssignment?> GetActiveAssignmentByContractIdAsync(long contractId, Guid ownerId, CancellationToken ct);
  public Task AddContractAsync(Contract contract);
  public Task AddApplicationAsync(ContractApplication application);
  public Task<bool> HasAlreadyAppliedAsync(long contractId, Guid candidateId, CancellationToken ct);
}