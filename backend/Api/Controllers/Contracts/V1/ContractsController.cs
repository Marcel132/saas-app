using backend.Api.Auth;
using backend.Api.Http;
using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Contracts.Commands;
using backend.Application.Features.Contracts.Queries;
using backend.Application.Security;
using backend.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Application.Abstractions.Pagination;

namespace backend.Api.Controllers.Contracts.V1;

[ApiVersion("1.0")]
[Authorize]
public class ContractsController(IDispatcher dispatcher) : BaseApiController(dispatcher)
{
  [AllowAnonymous]
  [HttpGet("public")]
  public async Task<IActionResult> GetPublicContracts([FromQuery] PublicContractQueryParams queryParams, CancellationToken ct)
  {
    var query = new GetPublicContractsQuery(
      QueryParams: queryParams
    );

    var result = await Dispatcher.QueryAsync<GetPublicContractsQuery, PagedResponse<PublicContractDto>>(query, ct);
    return result.ToActionResult(
      HttpContext,
      "Pobrano publiczne kontrakty",
      DomainCodes.Contract.Success
    );
  }

  [AllowAnonymous]
  [HttpGet("{contractId:long}")]
  public async Task<IActionResult> GetContractById([FromRoute] long contractId, CancellationToken ct)
  {
    var query = new GetContractByIdQuery(
      ContractId: contractId,
      UserId: TryCurrentUserId
    );
    var result = await Dispatcher.QueryAsync<GetContractByIdQuery, ContractDetailsDto>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano szczegóły kontraktu",
      DomainCodes.Contract.Success
    );

  }

  [HasPermission(Permissions.Contracts.Read)]
  [HttpGet]
  public async Task<IActionResult> GetOpenContracts([FromQuery] OpenContractQueryParams queryParams, CancellationToken ct)
  {
    var query = new GetOpenContractsQuery(
      UserId: CurrentUserId,
      QueryParams: queryParams
    );
    var result = await Dispatcher.QueryAsync<GetOpenContractsQuery, PagedResponse<OpenContractDto>>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano otwarte kontrakty",
      DomainCodes.Contract.Success
    );
  }

  [HasPermission(Permissions.ContractsSelf.Read)]
  [HttpGet("company")]
  public async Task<IActionResult> GetCompanyContracts([FromQuery] CompanyContractQueryParams queryParams, CancellationToken ct)
  {
    var query = new GetCompanyContractsQuery(
      UserId: CurrentUserId, 
      QueryParams: queryParams
    );

    var result = await Dispatcher.QueryAsync<GetCompanyContractsQuery, PagedResponse<CompanyContractDto>>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano kontrakty firmy",
      DomainCodes.Contract.Success
    );
  }

  [HasPermission(Permissions.Contracts.Create)]
  [HttpPost]
  public async Task<IActionResult> CreateContract([FromBody] CreateContractDto contractRequest, CancellationToken ct)
  {
    var command = new CreateContractCommand(
      AuthorId: CurrentUserId,
      Request: contractRequest
    );
    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Utworzono kontrakt",
      DomainCodes.Contract.Created
    );
  }

  [HasPermission(Permissions.Contracts.Update)]
  [HttpPatch("{contractId:long}/close")]
  public async Task<IActionResult> CloseContract([FromRoute] long contractId, CancellationToken ct)
  {
    var command = new CloseContractCommand(
      UserId: CurrentUserId, 
      ContractId: contractId
    );
    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Zamknięto kontrakt",
      DomainCodes.Contract.ClosedSuccessfully
    );
  }

  [HasPermission(Permissions.Contracts.Update)]
  [HttpPatch("{contractId:long}")]
  public async Task<IActionResult> UpdateContract([FromRoute] long contractId, [FromBody] UpdateContractDto request, CancellationToken ct)
  {
    var command = new UpdateContractCommand(
      UserId: CurrentUserId,
      ContractId: contractId,
      Request: request
    );
    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext, 
      "Zaktualizowano kontrakt",
      DomainCodes.Contract.Updated
    );
  }

  [HasPermission(Permissions.Contracts.ReadApplications)]
  [HttpGet("{contractId:long}/applications")]
  public async Task<IActionResult> GetContractApplications([FromRoute] long contractId, CancellationToken ct)
  {
    var query = new GetContractApplicationsQuery(
      UserId: CurrentUserId,
      ContractId: contractId
    );

    var result = await Dispatcher.QueryAsync<GetContractApplicationsQuery, List<ContractApplicationDto>>(query, ct);

    return result.ToActionResult(
      HttpContext,
      "Pobrano aplikacje",
      DomainCodes.Contract.Success
    );
  }

  [HasPermission(Permissions.Contracts.Apply)]
  [HttpPost("{contractId:long}/apply")]
  public async Task<IActionResult> ApplyToContract([FromRoute] long contractId, CancellationToken ct)
  {
    var command = new ApplyToContractCommand(
      CandidateId: CurrentUserId,
      ContractId: contractId
    );

    var result = await Dispatcher.SendAsync(command, ct);

    return result.ToActionResult(
      HttpContext,
      "Zaaplikowano",
      DomainCodes.Contract.Applied
    );
  }
}