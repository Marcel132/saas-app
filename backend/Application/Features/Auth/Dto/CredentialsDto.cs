namespace backend.Application.Features.Auth.Dto;

public sealed record CredentialsDto(
  string AuthToken,
  string RefreshToken
);