namespace backend.Application.Features.Users.Dto;
public class UserSummaryDto
{
  public int ActiveTasks { get; set; }
  public int ActiveOrders { get; set; }
  public int CompletedReports { get; set; }
  public int TotalReports { get; set; }
}