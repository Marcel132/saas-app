namespace backend.Application.Abstractions.Pagination;

public sealed record QueryParams
{
  public int Page { get; init; } = 1;
  public int PageSize { get; init; } = 20;
  public string? Search { get; init; } = null;
}