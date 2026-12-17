using System.ComponentModel.DataAnnotations;

namespace backend.Application.Abstractions.Pagination;

public sealed record PagedResponse<T>
{
  [Range(1, int.MaxValue)]
  public int Page { get; init; }
  
  [Range(1, 100)]
  public int PageSize { get; init; }
  public int TotalItems { get; init; }
  public int TotalPages { get; init; }
  public IReadOnlyList<T> Items { get; init; } = new List<T>();
}