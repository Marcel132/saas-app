using System.ComponentModel.DataAnnotations;

namespace backend.Application.Features.Auth.Dto;

public sealed record LoginRequestDto
{
  [Required]
  [EmailAddress]
  [StringLength(254)]
  public required string Email { get; init; }
  [Required]
  [StringLength(128, MinimumLength = 8)]
  public required string Password { get; init; } 
}