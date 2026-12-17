using backend.Domain.Entities;
using backend.Domain.Interfaces.Repositories;

namespace backend.Infrastructure.Persistence.Repositories;

public class ReportRepository : IReportRepository
{
  private readonly AppDbContext _context;
  public ReportRepository(
    AppDbContext appDbContext
  )
  {
    _context = appDbContext;
  }

  public async Task CreateReportAsync(ContractReport report, CancellationToken ct)
  {
    await _context.ContractReports.AddAsync(report, ct);
  }

  public async Task CreateRequestAsync(ContractRequest request, CancellationToken ct)
  {
    await _context.ContractRequests.AddAsync(request, ct);
  }
}