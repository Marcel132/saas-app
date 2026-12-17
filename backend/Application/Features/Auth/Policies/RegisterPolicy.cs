using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Auth.Commands;
using backend.Application.Validators;
using backend.Domain.Constants;
using backend.Domain.Common;

namespace backend.Application.Features.Auth.Policies;

public class RegisterPolicy : IRegisterPolicy
{


  public Result CanRegisterPentester(bool emailAlreadyExists, bool nicknameAlreadyExists, RegisterPentesterCommand req)
  {
    if (emailAlreadyExists)
      return Result.Failure(new Error(
        DomainCodes.User.AlreadyExists,
        "Błędne dane",
        ErrorType.Validation
      ));

    if (nicknameAlreadyExists)
      return Result.Failure(new Error(
        DomainCodes.User.AlreadyExists,
        "Taki pseudonim już istnieje",
        ErrorType.Validation
      ));

    if (!CredentialsFormatValidator.IsValidEmailFormat(req.Email))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidFormat,
        "Zły format: Email",
        ErrorType.Validation
      ));

    if (!CredentialsFormatValidator.IsValidPassword(req.Password))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidFormat,
        "Zły format: Hasło",
        ErrorType.Validation
      ));

    if (CredentialsFormatValidator.ContainsAnyOf(req.Password, [req.Email, req.FirstName, req.LastName]))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidFormat,
        "Zły format: Hasło zawiera Email i/lub Imię i/lub Nazwisko",
        ErrorType.Validation
      ));

    return Result.Success();
  }
  public Result CanRegisterCompany(bool emailAlreadyExists, bool nipAlreadyExists, RegisterCompanyCommand req)
  {
    if (emailAlreadyExists)
      return Result.Failure(new Error(
        DomainCodes.User.AlreadyExists,
        "Błędne dane",
        ErrorType.Validation
      ));
    
    if(nipAlreadyExists)
      return Result.Failure(new Error(
        DomainCodes.User.AlreadyExists,
        "Błedne dane",
        ErrorType.Validation
      ));

    if (!CredentialsFormatValidator.IsValidEmailFormat(req.Email))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidFormat,
        "Zły format: Email",
        ErrorType.Validation
      ));

    if (!CredentialsFormatValidator.IsValidPassword(req.Password))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidFormat,
        "Zły format: Hasło",
        ErrorType.Validation
      ));

    if (CredentialsFormatValidator.ContainsAnyOf(req.Password, [req.Email, req.Name]))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidFormat,
        "Zły format: Hasło zawiera Email i/lub Nazwę Firmy",
        ErrorType.Validation
      ));
    
    if(!CredentialsFormatValidator.IsValidNip(req.Nip))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidFormat,
        "Zły format: Nip nie może być w formacie xxx-xxx-xx-xx",
        ErrorType.Validation
      ));

    return Result.Success();
  }
}
