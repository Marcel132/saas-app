using backend.Application.Abstractions.CQRS;
using backend.Domain.Entities;

namespace backend.Application.Features.Auth.Policies;

public interface ILoginPolicy
{
  Result CanLogin(User? user);
}