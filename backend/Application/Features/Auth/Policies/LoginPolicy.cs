using backend.Application.Abstractions.CQRS;
using backend.Domain.Constants;
using backend.Domain.Common;
using backend.Domain.Entities;

namespace backend.Application.Features.Auth.Policies;

public class LoginPolicy : ILoginPolicy
{
  public Result CanLogin(User? user)
  {
    // * Note: To avoid user enumeration all messages and codes are the same 
    if (user is null)
      return Result.Failure(new Error(
        DomainCodes.Auth.InvalidCredentials,
        "Nieprawidłowy email lub hasło",
        ErrorType.Unauthorized
      ));

    if (!user.IsActive)
      return Result.Failure(new Error(
        DomainCodes.Auth.InvalidCredentials,
        "Nieprawidłowy email lub hasło",
        ErrorType.Unauthorized
      ));

    if (!user.CanLogin())
      return Result.Failure(new Error(
        DomainCodes.Auth.InvalidCredentials,
        "Nieprawidłowy email lub hasło",
        ErrorType.Unauthorized
      ));

    return Result.Success();
  }
}