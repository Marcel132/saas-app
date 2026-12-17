namespace backend.Application.Validators;

public sealed class CommonValidator
{
  public static bool NotEmpty<T>(T value) => value switch
  {
    null => false,
    string str => !string.IsNullOrWhiteSpace(str),
    Guid guid => guid != Guid.Empty,
    _ => !EqualityComparer<T>.Default.Equals(value, default)
  };

  public static bool IsValidUrl(string url)
  {
    if (string.IsNullOrWhiteSpace(url))
      return true;

    return Uri.TryCreate(url, UriKind.Absolute, out var uri)
      && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
  }

}