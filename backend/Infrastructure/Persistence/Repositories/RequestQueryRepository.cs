using backend.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Persistence.Repositories;

public class RequestQueryRepository : IRequestQueryRepository
{
  private readonly AppDbContext _context;

  public RequestQueryRepository(
    AppDbContext appDbContext
  )
  {
    _context = appDbContext;
  }

  public async Task<int> GetContractsRequestsCountAsync(long contractId, CancellationToken ct)
  {
    return await _context.ContractRequests
      .AsNoTracking()
      .Where(r => r.ContractAssignment.ContractId == contractId && r.IsActive)
      .CountAsync(ct);
  }
}