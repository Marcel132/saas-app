using backend.Domain.Constants;

public abstract class AppException : Exception
{
  /// <summary>
  /// Full code (for example: "AUTH-001_TOKEN EXPIRED")
  /// </summary>
  public string FullErrorCode { get; }

  /// <summary>
  /// Public code (for example: "AUTH-001")
  /// </summary>
  public string PublicErrorCode { get; }

  public string UserMessage { get; }

  protected AppException(
    string fullErrorCode,
    string userMessage,
    string? internalMessage = null
  ) : base(internalMessage ?? userMessage)
  {
    FullErrorCode = fullErrorCode;
    PublicErrorCode = ExtractPublicCode(fullErrorCode);
    UserMessage = userMessage;
  }

  private static string ExtractPublicCode(string fullCode)
  {
    if (string.IsNullOrWhiteSpace(fullCode))
      return "ERR-0000";

    var separatorIndex = fullCode.IndexOf("_");
    return separatorIndex > 0
      ? fullCode[..separatorIndex]
      : fullCode;
  }
}

public sealed class UnauthorizedAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.Unauthorized,
  userMessage ?? "Brak autoryzacji do wykonania tej operacji",
  internalMessage
);
public sealed class InvalidCredentialsAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.InvalidCredentials,
  userMessage ?? "Nieprawidłowe dane uwierzytelniania",
  internalMessage
);
public sealed class InvalidNameIdentifierAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.User.InvalidNameIdentifier,
  userMessage ?? "Nieprawidłowy identyfikator użytkownika",
  internalMessage
);
public sealed class TokenExpiredAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.TokenExpired,
  userMessage ?? "Token stracił ważność",
  internalMessage
);
public sealed class TokenTamperedAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.TokenTampered,
  userMessage ?? "Nieprawidłowa sesja uwierzytelniania",
  internalMessage
);
public sealed class NotFoundAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.General.NotFound,
  userMessage ?? "Nie znaleziono zasobu",
  internalMessage
);
public sealed class ConflictAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.General.Conflict,
  userMessage ?? "Wykryto konflikt",
  internalMessage
);
public sealed class BadRequestAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.General.BadRequest,
  userMessage ?? "Błędny request",
  internalMessage
);
public sealed class TokenNotFoundAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.TokenNotFound,
  userMessage ?? "Nie znaleziono tokena",
  internalMessage
);
public sealed class ForbiddenAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.Forbidden,
  userMessage ?? "Nieprawidłowe uprawnienia",
  internalMessage
);
public sealed class AccountBlockedAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.AccountBlocked,
  userMessage ?? "Zablokowane konto",
  internalMessage
);
public sealed class MissingRequiredFieldAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Validation.MissingRequiredField,
  userMessage ?? "Brakujące wymagane pola",
  internalMessage
);
public sealed class InternalServerAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.General.InternalServerError,
  userMessage ?? "Problem z serwerem",
  internalMessage
);
public sealed class InvalidFormatAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Validation.InvalidFormat,
  userMessage ?? "Błędny format danych",
  internalMessage
);
public sealed class ValueOutOfRangeAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Validation.ValueOutOfRange,
  userMessage ?? "Błędny zakres danych",
  internalMessage
);
public sealed class SessionNotFoundAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Auth.SessionNotFound,
  userMessage ?? "Nie znaleziono sesji",
  internalMessage
);
public sealed class SuspiciousActivityAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.Firewall.SuspiciousActivityDetected,
  userMessage ?? "Żądanie nie mogło zostać przetworzone",
  internalMessage
);
public sealed class InvalidOperationAppException(
  string? internalMessage = null,
  string? userMessage = null
) : AppException(
  DomainCodes.General.BadRequest,
  userMessage ?? "Nieprawidłowa operacja",
  internalMessage
);