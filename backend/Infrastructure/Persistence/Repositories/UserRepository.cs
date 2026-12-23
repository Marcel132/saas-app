using backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using backend.Domain.Interfaces.Repositories;

namespace backend.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
  private readonly AppDbContext _context;
  public UserRepository
  (
    AppDbContext context
  )
  {
    _context = context;
  }

  public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct)
  {
    return await _context.Users
      .AsNoTracking()
      .AnyAsync(u => 
        u.Email == email, 
        ct
      );
  }

  public async Task<bool> ExistsByNicknameAsync(string nickname, CancellationToken ct)
  {
    return await _context.Users
      .AsNoTracking()
      .AnyAsync(u =>
        u.PentesterProfile != null &&
        string.Equals(u.PentesterProfile.Nickname, nickname),
        ct
      );
  }
  public async Task<bool> ExistsByPublicNameAsync(string publicName, CancellationToken ct)
  {
    return await _context.Users
      .AsNoTracking()
      .AnyAsync(u => 
        u.CompanyProfile != null &&
        string.Equals(u.CompanyProfile.PublicName, publicName),
        ct
      );
  }
  public async Task<bool> ExistsByNipAsync(string nip, CancellationToken ct)
  {
    return await _context.Users
      .AsNoTracking()
      .AnyAsync(u => 
        u.CompanyProfile != null &&
        u.CompanyProfile.BillingData != null &&
        string.Equals(u.CompanyProfile.BillingData.Nip.Trim().ToLower(), nip),
        ct
      );
  }

  public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
  {
    email = email.Trim().ToLowerInvariant();
    return await _context.Users
      .FirstOrDefaultAsync(u => 
        u.Email == email,
        ct
      );
  }

  public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
  {
    return await _context.Users
      .Include(x => x.CompanyProfile)
      .Include(x => x.PentesterProfile)
      .FirstOrDefaultAsync(u => 
        u.Id == id,
        ct  
      );
  }

  public async Task AddAsync(User user, CancellationToken ct)
  {
    await _context.Users.AddAsync(user, ct);
  }

}