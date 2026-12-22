using backend.Application.Services;
using backend.Domain.Entities;
using backend.Domain.Interfaces;
using backend.Domain.Interfaces.Repositories;
using backend.Domain.Interfaces.Features;
using backend.Application.Features.Auth.Policies;
using backend.Infrastructure;
using backend.Infrastructure.Persistence.Repositories;
using backend.Infrastructure.Security;
using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Auth.Commands;
using backend.Application.Features.Auth.Shared;

public static class ServiceExtension
{
  public static IServiceCollection AddApplicationServices(this IServiceCollection services)
  {
    services.AddScoped<ICredentialsService, CredentialsService>();
    
    services.AddScoped<UserAuthenticationService>();

    services.AddScoped<TokenService>();
    services.AddScoped<RoleService>();
    services.AddScoped<AuthCredentialsIssuer>();

    services.AddScoped<UserRoleSynchronizer>();
    services.AddCqrsHandlers(typeof(LoginCommandHandler).Assembly);

    return services;
  }

  public static IServiceCollection AddDispatcher(this IServiceCollection services)
  {
    services.AddScoped<IDispatcher, Dispatcher>();

    return services;
  }

  public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
  {
    services.AddScoped<ILoginPolicy, LoginPolicy>();
    services.AddScoped<IRegisterPolicy, RegisterPolicy>();

    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<IUserQueryRepository, UserQueryRepository>();

    services.AddScoped<ISessionRepository, SessionRepository>();
    services.AddScoped<ISessionQueryRepository, SessionQueryRepository>();

    services.AddScoped<IRoleRepository, RoleRepository>();
    services.AddScoped<IContractRepository, ContractRepository>();
    services.AddScoped<IContractQueryRepository, ContractQueryRepository>();

    services.AddScoped<IApplicationRepository, ApplicationRepository>();
    services.AddScoped<IApplicationQueryRepository, ApplicationQueryRepository>();
    services.AddScoped<IAssignmentRepository, AssignmentRepository>();

    services.AddScoped<IRequestQueryRepository, RequestQueryRepository>();
    services.AddScoped<IRequestRepository, RequestRepository>();


    services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
    services.AddScoped<ITokenHasher, TokenHasher>();
    services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped<IAuthSessionService, AuthSessionService>();

    return services;

  }
}