using backend.Application.Abstractions.CQRS;
using backend.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Http;


public static class ResultExtensions
{
  public static IActionResult ToActionResult<T>(
    this Result<T> result,
    HttpContext context,
    string? successMessage = null,
    string? successCode = null)
  {
    if (result.IsFailure)
      return CreateFailureResult(result.Error, context);

    var successBody = HttpResponseFactory.CreateSuccessResponse(
      context, HttpResponseState.Success, successMessage, successCode, result.Value);

    return new ObjectResult(successBody) { StatusCode = (int)HttpResponseState.Success };
  }

  public static IActionResult ToActionResult(
    this Result result,
    HttpContext context,
    string? message = null,
    string? code = null)
  {
    if (result.IsFailure)
      return CreateFailureResult(result.Error, context);

    var successBody = HttpResponseFactory.CreateSuccessResponse<object>(
      context, HttpResponseState.Success, message, code);

    return new ObjectResult(successBody) { StatusCode = (int)HttpResponseState.Success };
  }

  private static ObjectResult CreateFailureResult(Error error, HttpContext context)
  {
    var httpState = MapToHttpState(error.Type);

    var failureBody = HttpResponseFactory.CreateFailureResponse<object>(
      context,
      httpState,
      error.Message,
      error.Code);

    return new ObjectResult(failureBody) { StatusCode = (int)httpState };
  }
  internal static HttpResponseState MapToHttpState(ErrorType errorType) => errorType switch
  {
    ErrorType.Validation => HttpResponseState.BadRequest,
    ErrorType.Unauthorized => HttpResponseState.Unauthorized,
    ErrorType.Forbidden => HttpResponseState.Forbidden,
    ErrorType.NotFound => HttpResponseState.NotFound,
    ErrorType.Conflict => HttpResponseState.Conflict,
    _ => HttpResponseState.ServerError
  };
}