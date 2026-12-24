using backend.Api.Auth;
using backend.Api.Http;
using backend.Application.Features.Users.Dto;
using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Users.Commands;
using backend.Application.Features.Users.Queries;
using backend.Application.Security;
using backend.Application.Services;
using backend.Domain.Constants;
using backend.Domain.Entities.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Controllers.Users.V1;

[ApiVersion("1.0")]
[Authorize]
public class UsersController(IDispatcher dispatcher) : BaseApiController(dispatcher)
{
  [HasPermission(Permissions.Users.Read)]
  [HttpGet("pentesters/{userId:guid}")]
  public async Task<IActionResult> GetPentesterProfileById([FromRoute] Guid userId, CancellationToken ct)
  {
    var query = new GetPentesterProfileByIdQuery(
      CurrentUserId,
      TargetUserId: userId
    );

    var result = await Dispatcher.QueryAsync<GetPentesterProfileByIdQuery, PentesterPublicDto>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano profil pentestera",
      DomainCodes.User.Retrieved
    );
  }

  [HasPermission(Permissions.Users.Read)]
  [HttpGet("companies/{userId:guid}")]
  public async Task<IActionResult> GetCompanyProfileById([FromRoute] Guid userId, CancellationToken ct)
  {
    var query = new GetCompanyProfileByIdQuery(
      CurrentUserId,
      TargetUserId: userId
    );

    var result = await Dispatcher.QueryAsync<GetCompanyProfileByIdQuery, CompanyPublicDto>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano profil firmy",
      DomainCodes.User.Retrieved
    );
  }

  [HasPermission(Permissions.Profile.Read)]
  [HttpGet("me")]
  public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
  {
    var query = new GetCurrentUserQuery(
      UserId: CurrentUserId
    );
    var result = await Dispatcher.QueryAsync<GetCurrentUserQuery, object>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano użytkownika",
      DomainCodes.User.Retrieved
    );
  }


  [HasPermission(Permissions.Profile.Update)]
  [HttpPatch("me/pentester")]
  public async Task<IActionResult> UpdateCurrentPentesterProfile([FromBody] UpdatePentesterProfileDto request, CancellationToken ct)
  {
    var command = new UpdatePentesterProfileCommand(
      CurrentUserId,
      Dto: request
    );

    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Pomyślnie zaktualizowano profil",
      DomainCodes.User.Updated
    );
  }

  [HasPermission(Permissions.Profile.Update)]
  [HttpPut("me/pentester/business")]
  public async Task<IActionResult> UpsertCurrentPentesterBusinessData([FromBody] UpsertPentesterBusinessDataDto request, CancellationToken ct)
  {
    var command = new UpsertPentesterBusinessDataCommand(
      CurrentUserId,
      Dto: request
    );

    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Pomyślnie zaktualizowano profil",
      DomainCodes.User.Updated
    );
  }

  [HasPermission(Permissions.Profile.Update)]
  [HttpPut("me/pentester/private-data")]
  public async Task<IActionResult> UpsertCurrentPentesterPrivateData([FromBody] UpsertPentesterPrivateDataDto request, CancellationToken ct)
  {
    var command = new UpsertPentesterPrivateDataCommand(
      CurrentUserId,
      Dto: request
    );

    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Pomyślnie zaktualizowano profil",
      DomainCodes.User.Updated
    );
  }


  [HasPermission(Permissions.Profile.Update)]
  [HttpPatch("me/company")]
  public async Task<IActionResult> UpdateCurrentCompanyProfile([FromBody] UpdateCompanyProfileDto request, CancellationToken ct)
  {
    var command = new UpdateCompanyProfileCommand(
      CurrentUserId,
      Dto: request
    );
    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Dane zostały zmienione pomyślnie",
      DomainCodes.User.Updated
    );
  }

  [HasPermission(Permissions.Profile.Update)]
  [HttpPut("me/company/billing")]
  public async Task<IActionResult> UpsertCurrentCompanyBillingData([FromBody] UpsertCompanyBillingDataDto request, CancellationToken ct)
  {
    var command = new UpsertCompanyBillingDataCommand(
      CurrentUserId,
      Dto: request
    );

    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Dane zostały zmienione pomyślnie",
      DomainCodes.User.Updated
    );
  }

  [HasPermission(Permissions.Profile.Delete)]
  [HttpDelete("me")]
  public async Task<IActionResult> DeleteCurrentUser(CancellationToken ct)
  {
    var command = new DeleteUserCommand(
      UserId: CurrentUserId
    );
    var result = await Dispatcher.SendAsync(command, ct);

    if (result.IsFailure)
    {
      return result.ToActionResult(HttpContext);
    }

    AuthCookies.ClearAuthCookie(Response);

    return result.ToActionResult(
      HttpContext,
      "Usunięto użytkownika",
      DomainCodes.User.Deleted
    );
  }

  [HasPermission(Permissions.Contracts.ReadOwn)]
  [HttpGet("me/contracts")]
  public async Task<IActionResult> GetCurrentUserContracts(CancellationToken ct, [FromQuery] ContractStatus? status = null)
  {
    var query = new GetCurrentUserContractsQuery(
      UserId: CurrentUserId,
      Status: status
    );
    var result = await Dispatcher.QueryAsync<GetCurrentUserContractsQuery, List<UserContractsDto>>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Kontrakty pobrane",
      DomainCodes.General.Success
    );
  }

  [HasPermission(Permissions.Applications.ReadOwn)]
  [HttpGet("me/applications")]
  public async Task<IActionResult> GetCurrentUserApplications(CancellationToken ct, [FromQuery] ContractApplicationStatus? status = null)
  {
    var query = new GetCurrentUserApplicationsQuery(
      UserId: CurrentUserId,
      Status: status
    );
    var result = await Dispatcher.QueryAsync<GetCurrentUserApplicationsQuery, List<UserApplicationsDto>>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano aplikacje",
      DomainCodes.General.Success
    );
  }
}