namespace backend.Application.Abstractions.CQRS;

public sealed class Dispacher : IDispacher
{
  private readonly IServiceProvider _serviceProvider;

  public Dispacher(IServiceProvider serviceProvider)
  {
    _serviceProvider = serviceProvider;
  }

  public Task<Result> SendAsync<TCommand>(TCommand command, CancellationToken ct) where TCommand : ICommand
  {
    var handler = _serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();
    return handler.HandleAsync(command, ct);
  }

  public Task<Result<TResult>> SendAsync<TCommand, TResult>(TCommand command, CancellationToken ct) where TCommand : ICommand<TResult>
  {
    var handler = _serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResult>>();
    return handler.HandleAsync(command, ct);
  }

  public Task<Result<TResult>> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken ct) where TQuery : IQuery<TResult>
  {
    var handler = _serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResult>>();
    return handler.HandleAsync(query, ct);
  }
}