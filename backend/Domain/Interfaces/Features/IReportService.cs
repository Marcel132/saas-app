using backend.Application.Features.Reports.Dto;

namespace backend.Domain.Interfaces.Features;

public interface IReportService
{
  public Task<List<PentesterReportDto>> GetPentesterReportsAsync(Guid userId, CancellationToken ct);
}