using backend.Application.Features.Reports.Dto;
using backend.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Persistence.Repositories;

public class ReportQueryRepository : IReportQueryRepository
{
  private readonly AppDbContext _context;

  public ReportQueryRepository(
    AppDbContext appDbContext
  )
  {
    _context = appDbContext;
  }

  public async Task<List<PentesterReportDto>> GetPentesterReportsAsync(Guid userId, CancellationToken ct)
  {
    return await _context.ContractReports
      .AsNoTracking()
      .OrderByDescending(cr => cr.CreatedAt)
      .Where(cr =>
        cr.ContractAssignment.PentesterId == userId &&
        cr.ContractAssignment.IsActive
      ).Select(cr => new PentesterReportDto
      {
        ReportId = cr.Id,
        AssignmentId = cr.AssignmentId,
        ContractId = cr.ContractAssignment.ContractId,
        CreatedAt = cr.CreatedAt,
        ReportStatus = cr.Status,
        Title = cr.ContractAssignment.Contract.Title,
        Requests = _context.ContractRequests
          .Where(r => r.AssignmentId == cr.AssignmentId && r.IsActive)
          .Select(r => new ReportRequestDto
          {
            RequestId = r.Id,
            Title = r.Title,
            Credentials = r.Credentials,
            Scope = r.Scope,
            Url = r.Url,
            Deadline = r.Deadline,
            Status = r.Status
          })
          .ToList()
      }).ToListAsync(ct);
  }

  public async Task<List<CompanyReportDto>> GetCompanyReportsAsync(Guid userId, CancellationToken ct)
  {
    return await _context.ContractReports
      .AsNoTracking()
      .OrderByDescending(cr => cr.CreatedAt)
      .Where(cr =>
        cr.ContractAssignment.Contract.AuthorId == userId
      )
      .Select(cr => new CompanyReportDto
      {
        AssignmentId = cr.AssignmentId,
        ContractId = cr.ContractAssignment.ContractId,
        CreatedAt = cr.CreatedAt,
        ReportId = cr.Id,
        ReportStatus = cr.Status,
        Title = cr.ContractAssignment.Contract.Title,
        Requests = _context.ContractRequests
          .Where(crr => 
            crr.ContractAssignment.Contract.AuthorId == userId
          )
          .Select(crr => new ReportRequestDto
          {
            Credentials = crr.Credentials,
            Deadline = crr.Deadline,
            Scope = crr.Scope,
            Title = crr.Title,
            Url = crr.Title,
            RequestId = cr.Id,
            Status = crr.Status
          }).ToList()
      }
      ).ToListAsync();
  }
  public async Task<int> GetContractsRequestsCountAsync(long contractId, CancellationToken ct)
  {
    return await _context.ContractRequests
      .AsNoTracking()
      .Where(r => r.ContractAssignment.ContractId == contractId && r.IsActive)
      .CountAsync(ct);
  }
}