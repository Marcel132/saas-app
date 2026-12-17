using backend.Api.Auth;
using backend.Api.Http;
using backend.Application.Features.Reports.Dto;
using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Reports.Commands;
using backend.Application.Features.Reports.Queries;
using backend.Application.Security;
using backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Controllers.Reports.V1;

[ApiVersion("1.0")]
[Authorize]
public class ReportsController(IDispatcher dispatcher) : BaseApiController(dispatcher)
{
  [HttpGet("pentester")]
  [HasPermission(Permissions.Reports.Read)]
  public async Task<IActionResult> GetPentesterReports(CancellationToken ct)
  {
    var query = new GetPentesterReportsQuery(
      UserId: CurrentUserId
    );

    var result = await Dispatcher.QueryAsync<GetPentesterReportsQuery, List<PentesterReportDto>>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano przypisane raporty pentestera",
      DomainCodes.General.Success
    );
  }
  [HttpGet("company")]
  [HasPermission(Permissions.Reports.Read)]
  public async Task<IActionResult> GetCompanyReports(CancellationToken ct)
  {
    var query = new GetCompanyReportsQuery(
      UserId: CurrentUserId
    );

    var result = await Dispatcher.QueryAsync<GetCompanyReportsQuery, List<CompanyReportDto>>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano raporty firmy właściciela",
      DomainCodes.General.Success
    );
  }

  [HttpPost]
  // TODO: Uncomment when permissions are implemented and added in database
  // [HasPermission(Permissions.Reports.Create)] 
  public async Task<IActionResult> CreateRequest(CreateRequestDto req, CancellationToken ct)
  {

    var command = new CreateRequestCommand(
      UserId: CurrentUserId,
      ContractId: req.ContractId,
      Title: req.Title,
      Url: req.Url,
      Scope: req.Scope,
      Credentials: req.Credentials,
      Deadline: req.Deadline!.Value
    );
    Console.WriteLine($"CreateRequest: {command.UserId}, {command.ContractId}, {command.Title}, {command.Url}, {command.Scope}, {command.Credentials}, {command.Deadline}");
    var result = await Dispatcher.SendAsync(command, ct);

    if(result.IsFailure)
      return result.ToActionResult(HttpContext);

    return result.ToActionResult(
      HttpContext,
      "Utworzono zgłoszenie",
      DomainCodes.General.Success
    );
  }
}