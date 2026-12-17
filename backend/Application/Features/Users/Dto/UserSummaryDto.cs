namespace backend.Application.Features.Users.Dto;
public sealed record UserSummaryDto
{
  public int ActiveTasks { get; init; }
  public int ActiveOrders { get; init; }
  public int CompletedReports { get; init; }
  public int TotalReports { get; init; }
}