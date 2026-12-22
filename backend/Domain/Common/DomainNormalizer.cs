using backend.Domain.Constants;

namespace backend.Domain.Common;

internal static class DomainNormalizer
{
  public static bool IsValidUrl(string? url)
  {
    if (string.IsNullOrWhiteSpace(url))
      return true;

    return Uri.TryCreate(url, UriKind.Absolute, out var uri)
      && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
  }
  public static string NormalizeRequired(string value, int maxLength, string? internalMsg = null, string? userMsg = null)
  {
    var trimmed = value?.Trim();

    if(string.IsNullOrWhiteSpace(trimmed) || trimmed.Length > maxLength)
      throw new BadRequestAppException(internalMsg, userMsg);
    
    return trimmed;
  }
  public static string? NormalizeOptional(string? value, int maxLength, string? internalMsg = null, string? userMsg = null)
  {
    if(string.IsNullOrWhiteSpace(value)) return null;

    var trimmed = value.Trim();

    if(trimmed.Length > maxLength)
      throw new BadRequestAppException(internalMsg, userMsg);

    return trimmed;
  }
  public static string? NormalizeUrl(string? url, string? internalMsg = null, string? userMsg = null)
  {
    var trimmed = NormalizeOptional(url, MaxLengths.Profile.Url, internalMsg, userMsg);
    if (trimmed is not null && !IsValidUrl(trimmed))
        throw new BadRequestAppException(internalMsg, userMsg);

    return trimmed;
  }
}