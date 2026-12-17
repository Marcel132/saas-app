namespace backend.Application.Abstractions.CQRS;

public interface IDispatcher
{
  Task<Result> SendAsync<TCommand>(TCommand command, CancellationToken ct) where TCommand : ICommand;
  Task<Result<TResult>> SendAsync<TCommand, TResult>(TCommand command, CancellationToken ct) where TCommand : ICommand<TResult>;
  Task<Result<TResult>> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken ct) where TQuery : IQuery<TResult>; 
}