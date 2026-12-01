using backend.Api.Http;
using backend.Application.Abstractions.CQRS;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Reports.Commands;

public sealed class CreateRequestCommandHandler : ICommandHandler<CreateRequestCommand>
{
  private readonly IReportRepository _repo;

  public CreateRequestCommandHandler(
    IReportRepository repo
  )
  {
    _repo = repo;
  }

  public async Task<Result> HandleAsync(CreateRequestCommand command, CancellationToken ct)
  {
    if(command.UserId == Guid.Empty)
      return Result.Failure(new Error(
        DomainCodes.Auth.InvalidCredentials,
        "Błędne dane wejściowe",
        HttpResponseState.Unauthorized
      ));

    if(string.IsNullOrWhiteSpace(command.Title) || string.IsNullOrWhiteSpace(command.Url) || string.IsNullOrWhiteSpace(command.Scope) || string.IsNullOrWhiteSpace(command.Credentials))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidValue,
        "Błędne dane wejściowe",
        HttpResponseState.BadRequest
      ));
    
    if(command.Deadline < DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)))
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidValue,
        $"Niepoprawna data deadline! Data nie może być krótsza niż {DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))}",
        HttpResponseState.BadRequest
      ));
    

    return Result.Success();
  }
}