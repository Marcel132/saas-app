using backend.Application.Features.Users.Dto;
using backend.Domain.Entities.Enum;
using backend.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Persistence.Repositories;

public class UserQueryRepository : IUserQueryRepository
{
  private readonly AppDbContext _context;
  public UserQueryRepository(AppDbContext context)
  {
    _context = context;
  }

  public async Task<RoleType> GetRoleTypeAsync(Guid userId, CancellationToken ct)
  {
    var user = await _context.Users
      .AsNoTracking()
      .Where(u => u.Id == userId && u.IsActive)
      .Select(u => new { u.RoleType })
      .FirstOrDefaultAsync(ct)
      ?? throw new NotFoundAppException();

    return user.RoleType;
  }
  public async Task<PentesterPublicDto?> GetPublicPentesterProfileByIdAsync(Guid userId, CancellationToken ct)
  {
    return await _context.PentesterProfiles
      .AsNoTracking()
      .Where(x => x.UserId == userId && x.User.IsActive)
      .Select(x => new PentesterPublicDto
      {
        Nickname = x.Nickname,
        UserId = x.UserId,
        Bio = x.Bio,
        GithubUrl = x.GithubUrl,
        LinkedinUrl = x.LinkedinUrl,
        WebsiteUrl = x.WebsiteUrl,
        ExperienceLevel = x.Experience,
        IsBusiness = x.Business != null
      })
      .FirstOrDefaultAsync(ct);
  }
  public async Task<CompanyPublicDto?> GetPublicCompanyProfileByIdAsync(Guid userId, CancellationToken ct)
  {
    return await _context.CompanyProfiles
      .AsNoTracking()
      .Where(x => x.UserId == userId && x.User.IsActive)
      .Select(x => new CompanyPublicDto
      {
        PublicName = x.PublicName,
        Bio = x.Bio,
        UserId = x.UserId,
        WebsiteUrl = x.WebsiteUrl
      })
      .FirstOrDefaultAsync(ct);
  }

  public async Task<PentesterPrivateDto> GetCurrentPentesterPrivateProfileAsync(Guid userId, CancellationToken ct)
  {
    return await _context.PentesterProfiles
      .AsNoTracking()
      .Where(x => x.UserId == userId && x.User.IsActive)
      .Select(x => new PentesterPrivateDto
      {
        UserId = x.User.Id,
        Email = x.User.Email,
        Role = x.User.RoleType,
        IsActive = x.User.IsActive,
        CreatedAt = x.User.CreatedAt,

        Phone = x.Phone,
        Bio = x.Bio,
        Nickname = x.Nickname,
        GithubUrl = x.GithubUrl,
        LinkedinUrl = x.LinkedinUrl,
        WebsiteUrl = x.WebsiteUrl,
        ExperienceLevel = x.Experience,

        Business = x.Business != null
          ? new PentesterBusinessDataDto(
            x.Business.Nip,
            x.Business.Name,
            new BillingAddressDto(
              x.Business.CompanyAddress.CountryCode,
              x.Business.CompanyAddress.City,
              x.Business.CompanyAddress.PostalCode,
              x.Business.CompanyAddress.Street
            )
          )
          : null,
        PrivateData = x.PrivateData != null
          ? new PentesterPrivateDataDto(
            x.PrivateData.FirstName,
            x.PrivateData.LastName,
            x.PrivateData.ResidentialAddress
          )
          : null,
      })
      .FirstOrDefaultAsync(ct)
      ?? throw new NotFoundAppException();
  }
  public async Task<CompanyPrivateDto> GetCurrentCompanyPrivateProfileAsync(Guid userId, CancellationToken ct)
  {
    return await _context.CompanyProfiles
      .AsNoTracking()
      .Where(x => x.UserId == userId && x.User.IsActive)
      .Select(x => new CompanyPrivateDto
      {
        UserId = x.UserId,
        Email = x.User.Email,
        Role = x.User.RoleType,
        IsActive = x.User.IsActive,
        CreatedAt = x.User.CreatedAt,

        Phone = x.Phone,
        Bio = x.Bio,
        PublicName = x.PublicName,
        WebsiteUrl = x.WebsiteUrl,
        BillingData = x.BillingData != null
          ? new CompanyBillingDataDto(
            x.BillingData.Nip,
            x.BillingData.Name,
            new BillingAddressDto(
              x.BillingData.Address.CountryCode,
              x.BillingData.Address.City,
              x.BillingData.Address.PostalCode,
              x.BillingData.Address.Street
            )
          )
          : null
      })
      .FirstOrDefaultAsync(ct)
      ?? throw new NotFoundAppException();
  }
  public async Task<List<UserContractsDto>> GetCurrentUserContractsAsync(Guid userId, ContractStatus? status, CancellationToken ct)
  {
    var query = _context.Contracts
      .AsNoTracking()
      .Where(c =>
        c.AuthorId == userId ||
        _context.ContractAssignments.Any(ca =>
          ca.ContractId == c.Id &&
          ca.PentesterId == userId
        )
      );

    if (status.HasValue)
      query = query.Where(c => c.Status == status.Value);

    return await query
      .Select(c => new UserContractsDto
      {
        ContractId = c.Id,
        Title = c.Title,
        Description = c.Description,
        ContractStatus = c.Status,
        CreatedAt = c.CreatedAt
      })
      .ToListAsync(ct);
  }
  public async Task<List<UserApplicationsDto>> GetApplicationsAsync(Guid userId, ContractApplicationStatus? status, CancellationToken ct)
  {
    var query = _context.ContractApplications
      .AsNoTracking()
      .Where(ca => ca.UserId == userId)
      .Join(
        _context.Contracts,
        ca => ca.ContractId,
        c => c.Id,
        (ca, c) => new UserApplicationsDto
        {
          ApplicationId = ca.Id,
          ContractId = ca.ContractId,
          // CompanyId = c.AuthorId,
          Title = c.Title,
          MaxBudget = c.MaxBudget,
          MaxRequests = c.MaxRequests,
          PricePerRequest = c.PricePerRequest,
          Status = ca.Status,
          AppliedAt = ca.AppliedAt
        }
      );

    if (status.HasValue)
      query = query.Where(ca => ca.Status == status.Value);

    return await query.ToListAsync(ct);
  }
  public async Task<UserSummaryDto> GetSummary(Guid userId, CancellationToken ct)
  {
    var activeTask = await _context.ContractAssignments
      .AsNoTracking()
      .CountAsync(ca =>
        ca.PentesterId == userId &&
        ca.Contract.Status == ContractStatus.InProgress,
        ct
      );

    var activeOrders = await _context.Contracts
      .AsNoTracking()
      .CountAsync(c =>
        c.AuthorId == userId &&
        (
          c.Status == ContractStatus.Open ||
          c.Status == ContractStatus.InProgress
        ),
        ct
      );

    return new UserSummaryDto()
    {
      ActiveTasks = activeTask,
      ActiveOrders = activeOrders,
    };
  }
}