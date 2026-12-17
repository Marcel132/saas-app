using backend.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using backend.Domain.Entities;
using backend.Domain.Entities.Enum;

namespace backend.Infrastructure.Persistence.Repositories;

public class ContractRepository : IContractRepository
{
  private readonly AppDbContext _context;
  public ContractRepository(AppDbContext context)
  {
    _context = context;
  }

  public async Task<Contract?> GetContractByIdAsync(long contractId, CancellationToken ct)
  {
    return await _context.Contracts
      .FirstOrDefaultAsync(c => c.Id == contractId, ct);
  }
  public async Task<ContractAssignment?> GetActiveAssignmentByContractIdAsync(long contractId, Guid ownerId, CancellationToken ct)
  {
    return await _context.ContractAssignments
      .Include(a => a.Contract)
      .FirstOrDefaultAsync(a =>
        a.ContractId == contractId &&
        a.Contract.AuthorId == ownerId &&
        a.IsActive
      );
  }

  public async Task AddContractAsync(Contract contract)
  {
    await _context.Contracts.AddAsync(contract);
  }

  public async Task AddApplicationAsync(ContractApplication application)
  {
    await _context.ContractApplications.AddAsync(application);
  }
  public async Task<bool> HasAlreadyAppliedAsync(long contractId, Guid candidateId, CancellationToken ct)
  {
    return await _context.ContractApplications
      .AnyAsync(a =>
        a.ContractId == contractId &&
        a.UserId == candidateId &&
        a.Status == ContractApplicationStatus.Pending,
        ct
      );
  }
}