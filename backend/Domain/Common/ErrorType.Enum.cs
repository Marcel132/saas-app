namespace backend.Domain.Common;

public enum ErrorType
{
  None = 0,
  Validation,
  Unauthorized,
  Forbidden,
  NotFound,
  NotSupported,
  Conflict,
  Failure
}