using backend.Application.Features.Users.Dto;
using backend.Domain.Entities.Enum;

namespace backend.Domain.Interfaces.Repositories;

public interface IUserQueryRepository
{
  // GetAllAsync (admin) 

  Task<RoleType> GetRoleTypeAsync(Guid userId, CancellationToken ct);

  Task<CompanyPublicDto?> GetPublicCompanyProfileByIdAsync(Guid userId, CancellationToken ct);
  Task<PentesterPublicDto?> GetPublicPentesterProfileByIdAsync(Guid userId, CancellationToken ct);

  Task<PentesterPrivateDto> GetCurrentPentesterPrivateProfileAsync(Guid userId, CancellationToken ct);
  Task<CompanyPrivateDto> GetCurrentCompanyPrivateProfileAsync(Guid userId, CancellationToken ct);

  Task<List<UserContractsDto>> GetCurrentUserContractsAsync(Guid userId, ContractStatus? status, CancellationToken ct);
  Task<List<UserApplicationsDto>> GetApplicationsAsync(Guid userId, ContractApplicationStatus? status, CancellationToken ct);
  Task<UserSummaryDto> GetSummary(Guid userId, CancellationToken ct);
}