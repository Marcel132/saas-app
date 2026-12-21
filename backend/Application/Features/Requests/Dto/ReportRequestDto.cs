using backend.Domain.Entities.Enum;

namespace backend.Application.Features.Reports.Dto;

public sealed record ReportRequestDto
{
  public long RequestId { get; init; }
  public required string Title { get; init; }
  public required string Scope { get; init; }
  public required string Credentials { get; init; }
  public required string Url { get; init; }
  public DateOnly Deadline { get; init; }
  public ContractRequestStatus Status { get; init; }
}