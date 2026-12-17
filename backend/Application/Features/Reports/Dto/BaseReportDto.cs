using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Reports.Dto;

public abstract record BaseReportDto
{
  public long ReportId { get; init; }
  public long AssignmentId { get; init; }
  public long ContractId { get; init; }
  public required string Title { get; init; }
  public ContractReportStatus ReportStatus { get; init; }
  public DateTime CreatedAt { get; init; }
  public IReadOnlyCollection<ReportRequestDto> Requests { get; init; } = [];
  
}