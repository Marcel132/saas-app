using backend.Domain.Entities;
using backend.Domain.Interfaces.Repositories;

namespace backend.Infrastructure.Persistence.Repositories;

public class RequestRepository : IRequestRepository
{
  private readonly AppDbContext _context;
  public RequestRepository(
    AppDbContext appDbContext
  )
  {
    _context = appDbContext;
  }

  public async Task CreateRequestAsync(ContractRequest request, CancellationToken ct)
  {
    await _context.ContractRequests.AddAsync(request, ct);
  }
}