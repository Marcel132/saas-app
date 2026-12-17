using System.Globalization;
using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Persistence.Extensions;

public static class ContractQueryExtensions
{
  public static IQueryable<Contract> ApplySearch(this IQueryable<Contract> query, string? search)
  {
    if (string.IsNullOrWhiteSpace(search))
      return query;

    var trimmed = search.Trim();
    var escaped = EscapedLike(trimmed);

    var isPrice = decimal.TryParse(
      trimmed.Replace(',', '.'),
      NumberStyles.Number,
      CultureInfo.InvariantCulture,
      out var price
    );

    return query.Where(c =>
      EF.Functions.ILike(c.Title, $"%{escaped}%") ||
      EF.Functions.ILike(c.Description, $"%{escaped}%") ||
      (isPrice && c.PricePerRequest == price)
    );
  }

  private static string EscapedLike(string search) => 
    search
      .Replace(@"\", @"\\")
      .Replace("%", @"\%")
      .Replace("_", @"\_");

}