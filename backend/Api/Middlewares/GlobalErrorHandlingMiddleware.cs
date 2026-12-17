using System.Net;
using backend.Api.Http;
using backend.Domain.Constants;

namespace backend.Api.Middlewares;

public class GlobalErrorHandlingMiddleware
{
  private readonly RequestDelegate _next;
  private readonly ILogger<GlobalErrorHandlingMiddleware> _logger;

  public GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger)
  {
    _next = next;
    _logger = logger;
  }

  public async Task InvokeAsync(HttpContext context)
  {
    try
    {
      await _next(context);
    }
    catch (Exception ex)
    {
      await HandleExceptionAsync(context, ex);
    }
  }

  private async Task HandleAppExceptionAsync(HttpContext context, AppException ex)
  {
    _logger.LogWarning(
      "{Code}: {Message} {Method} {Path}", 
      ex.FullErrorCode, 
      ex.Message,
      context.Request.Method, 
      context.Request.Path
    );

    var (status, state) = ex switch
    {
      UnauthorizedAppException
      or InvalidCredentialsAppException
      or InvalidNameIdentifierAppException
      or TokenExpiredAppException
      or TokenNotFoundAppException
      or SessionNotFoundAppException => (HttpStatusCode.Unauthorized, HttpResponseState.Unauthorized),

      TokenTamperedAppException 
      or ForbiddenAppException
      or AccountBlockedAppException
      or SuspiciousActivityAppException => (HttpStatusCode.Forbidden, HttpResponseState.Forbidden),
      
      NotFoundAppException => (HttpStatusCode.NotFound, HttpResponseState.NotFound),
      ConflictAppException => (HttpStatusCode.Conflict, HttpResponseState.Conflict),

      BadRequestAppException
      or MissingRequiredFieldAppException
      or InvalidFormatAppException
      or ValueOutOfRangeAppException
      or InvalidOperationAppException => (HttpStatusCode.BadRequest, HttpResponseState.BadRequest),


      InternalServerAppException => (HttpStatusCode.InternalServerError, HttpResponseState.ServerError),
      _ => (HttpStatusCode.InternalServerError, HttpResponseState.ServerError)
    };

    var isPrivileged = context.User.IsInRole("Admin");

    var response = HttpResponseFactory.CreateFailureResponse<object>(
      context,
      state,
      isPrivileged ? ex.Message : ex.UserMessage,
      isPrivileged ? ex.FullErrorCode : ex.PublicErrorCode
    );

    context.Response.StatusCode = (int)status;
    context.Response.ContentType = "application/json";

    await context.Response.WriteAsJsonAsync(response);
  }

  private async Task HandleExceptionAsync(HttpContext context, Exception ex)
  {
    if (context.Response.HasStarted)
    {
      _logger.LogWarning(ex, "Response has already started for {Method} {Path}", context.Request.Method, context.Request.Path);
      return;
    }

    if (ex is AppException appEx)
    {
      await HandleAppExceptionAsync(context, appEx);
      return;
    }

    _logger.LogError(ex,
      "Unhandled exception at {Path} {Method}",
      context.Request.Path,
      context.Request.Method
    );

    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "application/json";

    var response = HttpResponseFactory.CreateFailureResponse<object>(
      context,
      HttpResponseState.ServerError,
      null,
      DomainCodes.General.InternalServerError
    );

    await context.Response.WriteAsJsonAsync(response);
  }
}

