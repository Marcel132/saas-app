using backend.Application.Abstractions.CQRS;
using backend.Application.Validators;
using backend.Domain.Constants;
using backend.Domain.Common;
using backend.Domain.Entities;
using backend.Domain.Interfaces;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Reports.Commands;

public sealed class CreateRequestCommandHandler : ICommandHandler<CreateRequestCommand>
{
  private readonly IRequestRepository _requestRepository;
  private readonly IRequestQueryRepository _requestQueryRepository;
  private readonly IContractRepository _contractRepository;
  private readonly IUnitOfWork _unitOfWork;

  public CreateRequestCommandHandler(
    IRequestRepository requestRepository,
    IRequestQueryRepository requestQueryRepository,
    IContractRepository contractRepository,
    IUnitOfWork unitOfWork
  )
  {
    _requestRepository = requestRepository;
    _requestQueryRepository = requestQueryRepository;
    _contractRepository = contractRepository;
    _unitOfWork = unitOfWork;
  }

  public async Task<Result> HandleAsync(CreateRequestCommand command, CancellationToken ct)
  {
    var validationResult = Validator(command);
    if (validationResult.IsFailure)
      return validationResult;

    var assignment = await _contractRepository.GetActiveAssignmentByContractIdAsync(command.ContractId, command.UserId, ct);
    if (assignment is null)
      return Result.Failure(new Error(
        DomainCodes.General.NotFound,
        "Nieznaleziono aktywnego przypisania do kontraktu dla podanego użytkownika",
        ErrorType.NotFound
      ));
    var currentRequestsCount = await _requestQueryRepository.GetContractsRequestsCountAsync(command.ContractId, ct);

    if (assignment.Contract.MaxRequests <= currentRequestsCount)
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidValue,
        "Nie można utworzyć kolejnego requestu, ponieważ osiągnięto maksymalną liczbę requestów dla tego kontraktu",
        ErrorType.Validation
      ));

    var request = new ContractRequest(
      assignmentId: assignment.Id,
      title: command.Title,
      url: command.Url,
      scope: command.Scope,
      credentials: command.Credentials,
      deadline: command.Deadline
    );

    await _requestRepository.CreateRequestAsync(request, ct);
    await _unitOfWork.SaveChangesAsync(ct);
    return Result.Success();
  }

  private Result Validator(CreateRequestCommand command)
  {
    if (!CommonValidator.NotEmpty(command.UserId))
      return ValidatorFailureResult();

    if (!CommonValidator.NotEmpty(command.ContractId))
      return ValidatorFailureResult();

    if (!CommonValidator.NotEmpty(command.Title) || command.Title.Length > 256)
      return ValidatorFailureResult();

    if (!CommonValidator.NotEmpty(command.Url) || command.Url.Length > 256 || !Uri.IsWellFormedUriString(command.Url, UriKind.Absolute))
      return ValidatorFailureResult();

    if (!CommonValidator.IsValidUrl(command.Scope) || command.Scope.Length > 256)
      return ValidatorFailureResult();

    if (!CommonValidator.NotEmpty(command.Credentials) || command.Credentials.Length > 512)
      return ValidatorFailureResult();

    if (!CommonValidator.NotEmpty(command.Deadline) || command.Deadline < DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)))
      return ValidatorFailureResult();


    return Result.Success();
  }

  private Result ValidatorFailureResult()
  {
    return Result.Failure(new Error(
      DomainCodes.Validation.InvalidValue,
      "Niepoprawne dane wejściowe",
        ErrorType.Validation
    ));
  }
}