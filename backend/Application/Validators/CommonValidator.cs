public sealed class CommonValidator
{
  public static bool NotEmpty<T>(T value) => value switch
  {
    null => false,
    string str => !string.IsNullOrWhiteSpace(str),
    Guid guid => guid != Guid.Empty,
    _ => !EqualityComparer<T>.Default.Equals(value, default)
  };

}