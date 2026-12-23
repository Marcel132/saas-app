using backend.Domain.Entities;

namespace backend.Domain.Interfaces.Repositories;

/// <summary>
/// Repository for user persistence 
/// All data are normalized before comparisons
/// </summary>
public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct);
    Task<bool> ExistsByNicknameAsync(string nickname, CancellationToken ct);
    Task<bool> ExistsByPublicNameAsync(string publicName, CancellationToken ct);
    Task<bool> ExistsByNipAsync(string nip, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
}