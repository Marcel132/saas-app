using backend.Application.Abstractions.CQRS;
using backend.Application.Abstractions.Pagination;
using backend.Domain.Common;
using backend.Domain.Constants;

namespace backend.Application.Validators;
public static class QueryParamsValidator
{
  private const int MaxPageSize = 50;
  private const int MaxSearchLength = 100;
  public static Result Validate(BaseQueryParams queryParams, Guid? userId)
  {
    
    if(userId is not null && userId == Guid.Empty)
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidValue,
        "Niepoprawny GUID",
        ErrorType.Validation
      ));
    
    if (queryParams.Page <= 0 || queryParams.PageSize <= 0 || queryParams.PageSize > MaxPageSize)
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidValue,
        "Niepoprawne parametry",
        ErrorType.Validation
      ));

    if (!string.IsNullOrWhiteSpace(queryParams.Search) && queryParams.Search.Length > MaxSearchLength)
      return Result.Failure(new Error(
        DomainCodes.Validation.InvalidValue,
        "Niepoprawny parametr 'search'",
        ErrorType.Validation
      ));

    return Result.Success();
  }
}