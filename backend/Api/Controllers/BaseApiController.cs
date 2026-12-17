using backend.Application.Abstractions.CQRS;
using backend.Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]

public abstract class BaseApiController : ControllerBase
{
  protected IDispatcher Dispatcher { get; }

  protected BaseApiController(IDispatcher dispatcher)
  {
    Dispatcher = dispatcher;
  }

  protected Guid CurrentUserId => UserContextExtension.GetUserId(User);
  protected Guid? TryCurrentUserId => UserContextExtension.TryGetUserId(User);
  protected string UserIpAddress => UserContextExtension.GetUserIp(HttpContext);
  protected string UserAgent => UserContextExtension.GetUserAgent(HttpContext);
}