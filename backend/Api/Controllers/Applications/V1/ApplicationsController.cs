using backend.Api.Auth;
using backend.Api.Http;
using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Applications.Commands;
using backend.Application.Security;
using backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Controllers.Applications.V1;

[ApiVersion("1.0")]
[Authorize]
public class ApplicationsController(IDispatcher dispatcher) : BaseApiController(dispatcher)
{
  [HasPermission(Permissions.Applications.Review)]
  [HttpPatch("{applicationId}/accept")]
  public async Task<IActionResult> AcceptApplication([FromRoute] long applicationId, CancellationToken ct)
  {
    var command = new AcceptApplicationCommand(
      UserId: CurrentUserId,
      ApplicationId: applicationId
    );
    var result = await Dispatcher.SendAsync(command, ct);

    if(result.IsFailure)
      return result.ToActionResult(HttpContext);

    return result.ToActionResult(
      HttpContext,
      "Zaakceptowano aplikację",
      DomainCodes.General.Success
    );
  }
  
  [HasPermission(Permissions.Applications.Review)]
  [HttpPatch("{applicationId}/reject")]
  public async Task<IActionResult> RejectApplication([FromRoute] long applicationId, CancellationToken ct)
  {
    var command = new RejectApplicationCommand(
      UserId: CurrentUserId,
      ApplicationId: applicationId
    );

    var result = await Dispatcher.SendAsync(command, ct);

    if(result.IsFailure)
      return result.ToActionResult(HttpContext);

    return result.ToActionResult(
      HttpContext,
      "Pomyślnie odrzucono aplikację",
      DomainCodes.General.Success
    );
  }
}