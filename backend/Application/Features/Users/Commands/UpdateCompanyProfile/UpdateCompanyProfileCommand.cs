using backend.Application.Abstractions.CQRS;
using backend.Application.Features.Users.Dto;

namespace backend.Application.Features.Users.Commands;

public sealed record UpdateCompanyProfileCommand(
  Guid CurrentUserId,
  UpdateCompanyProfileDto Command
) : ICommand;