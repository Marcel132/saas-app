using backend.Application.Abstractions.CQRS;
using backend.Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]

public abstract class BaseApiController : ControllerBase
{
  protected IDispacher Dispacher { get; }

  protected BaseApiController(IDispacher dispacher)
  {
    Dispacher = dispacher;
  }

  protected Guid CurrentUserId => UserContextExtension.GetUserId(User);
  protected Guid? TryCurrentUserId => UserContextExtension.TryGetUserId(User);
}