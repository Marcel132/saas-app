using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace backend.Application.Validators;

public static class CredentialsFormatValidator
{
  private static readonly EmailAddressAttribute EmailValidator = new();
  private static readonly Regex PasswordRegex = new(
    @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).{8,64}$",
    RegexOptions.Compiled,
    TimeSpan.FromMilliseconds(100)
  );
  private static readonly int[] NipWeights = [6, 5, 7, 2, 3, 4, 5, 6, 7];

  public static bool IsValidEmailFormat(string? email)
    => !string.IsNullOrWhiteSpace(email) && EmailValidator.IsValid(email);

  public static bool IsValidPassword(string? password)
    => !string.IsNullOrEmpty(password) && PasswordRegex.IsMatch(password);

  public static bool IsValidNip(string? nip)
  {
    if (string.IsNullOrWhiteSpace(nip) || nip.Length != 10)
      return false;

    int sum = 0;
    for (int i = 0; i < 9; i++)
    {
      if (!char.IsAsciiDigit(nip[i]))
        return false;

      sum += (nip[i] - '0') * NipWeights[i];
    }

    if (!char.IsAsciiDigit(nip[9]))
      return false;

    int control = sum % 11;
    return control != 10 && control == (nip[9] - '0');
  }

  public static bool ContainsAnyOf(string? target, params string[] sensitiveValues)
  {
    if (string.IsNullOrWhiteSpace(target))
      return false;

    foreach (var value in sensitiveValues)
    {
      if (string.IsNullOrWhiteSpace(value))
        continue;

      if (target.Contains(value, StringComparison.OrdinalIgnoreCase))
        return true;
    }

    return false;
  }
}