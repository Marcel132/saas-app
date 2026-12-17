using backend.Api.Http;
using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Auth.Commands;
using backend.Application.Services;
using backend.Application.Features.Auth.Dto;
using backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Controllers.Auth.V1;

[ApiVersion("1.0")]
public class AuthController(IDispatcher dispatcher) : BaseApiController(dispatcher)
{
  // -------------------------------
  // path: /auth
  // -------------------------------
  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<IActionResult> LoginUser([FromBody] LoginRequestDto req, CancellationToken ct)
  {
    var command = new LoginCommand(
      req.Email,
      req.Password,
      UserIpAddress,
      UserAgent
    );

    var credentials = await Dispatcher.SendAsync<LoginCommand, CredentialsDto>(command, ct);

    if (credentials.IsFailure)
      return credentials.ToActionResult(
        HttpContext
      );

    AuthCookies.SetAuthCookie(Response, credentials.Value.RefreshToken, credentials.Value.AuthToken);

    return Result.Success().ToActionResult(
      HttpContext,
      "Zalogowano",
      DomainCodes.Auth.LoginSucceeded
    );
  }

  [AllowAnonymous]
  [HttpPost("register/pentester")]
  public async Task<IActionResult> RegisterPentester([FromBody] RegisterPentesterRequestDto req, CancellationToken ct)
  {
    var command = new RegisterPentesterCommand(
      Email: req.Email,
      Password: req.Password,
      FirstName: req.FirstName,
      LastName: req.LastName,
      NickName: req.NickName,
      Phone: req.Phone,
      Country: req.Country,
      City: req.City,
      Street: req.Street,
      PostalCode: req.PostalCode,
      Bio: req.Bio,
      GithubUrl: req.GithubUrl,
      LinkedinUrl: req.LinkedinUrl,
      ExperienceLevel: req.ExperienceLevel,
      IpAddress: UserIpAddress,
      UserAgent: UserAgent
    );

    var credentials = await Dispatcher.SendAsync<RegisterPentesterCommand, CredentialsDto>(command, ct);
    if (credentials.IsFailure)
      return credentials.ToActionResult(
        HttpContext
      );

    var creds = credentials.Value;

    AuthCookies.SetAuthCookie(Response, creds.RefreshToken, creds.AuthToken);

    return Result.Success().ToActionResult(
      HttpContext,
      "Zarejestrowano",
      DomainCodes.User.Created
    );
  }

  [AllowAnonymous]
  [HttpPost("register/company")]
  public async Task<IActionResult> RegisterCompany([FromBody] RegisterCompanyRequestDto req, CancellationToken ct)
  {
    var command = new RegisterCompanyCommand(
      Email: req.Email,
      Password: req.Password,
      Nip: req.Nip,
      Name: req.Name,
      Phone: req.Phone,
      City: req.City,
      Country: req.Country,
      PostalCode: req.PostalCode,
      Street: req.Street,
      Bio: req.Bio ?? string.Empty,
      WebsiteUrl: req.WebsiteUrl ?? string.Empty,
      IpAddress: UserIpAddress,
      UserAgent: UserAgent
    );

    var credentials = await Dispatcher.SendAsync<RegisterCompanyCommand, CredentialsDto>(command, ct);
    
    if (credentials.IsFailure)
      return credentials.ToActionResult(
        HttpContext
      );

    var creds = credentials.Value;

    AuthCookies.SetAuthCookie(Response, creds.RefreshToken, creds.AuthToken);

    return Result.Success().ToActionResult(
      HttpContext,
      "Zarejestrowano",
      DomainCodes.User.Created
    );
  }


  [AllowAnonymous]
  [HttpPost("logout")]
  public async Task<IActionResult> LogoutUser(CancellationToken ct)
  {
    var refreshToken = AuthCookies.GetRefreshToken(Request);
    // TODO: Log device info on logout for security auditing
    // TODO: Deleted session and tokens from database on user ip or user agent change to prevent session hijacking
    var command = new LogoutCommand(
      RefreshToken: refreshToken
    );

    var result = await Dispatcher.SendAsync(command, ct);

    if (result.IsSuccess)
      AuthCookies.ClearAuthCookie(Response);
    
    return result.ToActionResult(
      HttpContext,
      "Wylogowano",
      DomainCodes.Auth.LogoutSucceeded
    );
  }

  [AllowAnonymous]
  [HttpPost("refresh-token")]
  public async Task<IActionResult> RefreshToken(CancellationToken ct)
  {
    var refreshToken = AuthCookies.GetRefreshToken(Request);

    var command = new RefreshTokenCommand(
      IpAddress: UserIpAddress,
      UserAgent: UserAgent,
      RefreshToken: refreshToken
    );

    var result = await Dispatcher.SendAsync<RefreshTokenCommand, CredentialsDto>(command, ct);
    if (result.IsFailure){
      AuthCookies.ClearAuthCookie(Response);
      return result.ToActionResult(
        HttpContext
      );
    }

    var resultValue = result.Value;

    AuthCookies.SetAuthCookie(Response, resultValue.RefreshToken, resultValue.AuthToken);

    return Result.Success().ToActionResult(
      HttpContext,
      "Odświeżono refresh token",
      DomainCodes.Auth.RefreshSucceeded
    );
  }
}