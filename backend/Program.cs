using backend.Api.Auth;
using backend.Api.Http;
using backend.Api.Middlewares;
using backend.Application.Config;
using backend.Domain.Constants;
using backend.Domain.Entities.Enum;
using backend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi("Backend");
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
      options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
      options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddCors(options =>
{
  options.AddPolicy("AngularPolicy", policy =>
  {
    policy
      .WithOrigins("http://localhost:4200")
      .WithMethods(HttpMethodsAllowed.Methods)
      .AllowAnyHeader()
      .AllowCredentials();
  });
});


builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection"),
    o => o
      .MigrationsHistoryTable(HistoryRepository.DefaultTableName, DbSchemas.Migrations)
      .MapEnum<ContractStatus>("contract_status")
      .MapEnum<ContractReportStatus>("report_status")
      .MapEnum<ContractApplicationStatus>("application_status")
      .MapEnum<RoleType>("role_type")
      .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
  )
);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
  options.InvalidModelStateResponseFactory = context =>
  {
    return new BadRequestObjectResult(
      HttpResponseFactory.CreateFailureResponse<object>(
        context.HttpContext,
        HttpResponseState.BadRequest,
        "Niepoprawne dane",
        DomainCodes.Validation.InvalidFormat
      )
    );
  };
});

builder.Services.Configure<AuthCookiesOptions>(
    builder.Configuration.GetSection("AuthCookies"));
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));


builder.Services.AddApiVersioning(options =>
{
  options.DefaultApiVersion = new ApiVersion(1, 0);
  options.AssumeDefaultVersionWhenUnspecified = true;
  options.ReportApiVersions = true;
});

builder.Services.AddAuthentication("CookieAuth")
    .AddScheme<AuthenticationSchemeOptions, CookieAuthHandler>(
        "CookieAuth", null);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
  options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

  // TODO: In production environment (Docket / Nginx / Reverse Proxy) uncomment this and set proxy:
  // options.KnownProxies.Clear();
  // options.KnownNetworks.Clear();
  // options.KnownNetworks.Add(new IPNetwork(IPAddress.Parse("172.16.0.0"), 12));
});

builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddAuthorization();

builder.Services.AddDispatcher();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

var app = builder.Build();

app.UseMiddleware<GlobalErrorHandlingMiddleware>();
app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}
else
{
  app.UseHttpsRedirection();
}

app.UseCors("AngularPolicy");

app.UseMiddleware<NetworkMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
