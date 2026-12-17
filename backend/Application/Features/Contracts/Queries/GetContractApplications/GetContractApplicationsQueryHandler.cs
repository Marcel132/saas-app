using backend.Application.Features.Contracts.Dto;
using backend.Application.Abstractions.CQRS;
using backend.Domain.Constants;
using backend.Domain.Common;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Contracts.Queries;

public sealed class GetContractApplicationsQueryHandler : IQueryHandler<GetContractApplicationsQuery, List<ContractApplicationDto>>
{
  private readonly IContractQueryRepository _repoQuery;
  private readonly IContractRepository _repo;

  public GetContractApplicationsQueryHandler(
    IContractQueryRepository contractQueryRepository,
    IContractRepository contractRepository
  )
  {
    _repoQuery = contractQueryRepository;
    _repo = contractRepository;
  }

  public async Task<Result<List<ContractApplicationDto>>> HandleAsync(GetContractApplicationsQuery query, CancellationToken ct)
  {
    if (query.UserId == Guid.Empty || query.ContractId <= 0)
      return Result<List<ContractApplicationDto>>.Failure(new Error(
        DomainCodes.Validation.InvalidValue,
        "Niepoprawne dane wejściowe",
        ErrorType.Validation
      ));

    var contract = await _repo.GetContractByIdAsync(query.ContractId, ct);

    if (contract is null)
      return Result<List<ContractApplicationDto>>.Failure(new Error(
        DomainCodes.Contract.NotFound,
        "Nie znaleziono kontraktu",
        ErrorType.NotFound
      ));

    if (contract.AuthorId != query.UserId)
      return Result<List<ContractApplicationDto>>.Failure(new Error(
        DomainCodes.Auth.Forbidden,
        "Nie masz uprawnień do zarządzania kontraktem",
        ErrorType.Forbidden
      ));

    return await _repoQuery.GetContractApplicationsAsync(query.ContractId, ct);
  }
}