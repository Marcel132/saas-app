using backend.Domain.Entities;

namespace backend.Domain.Interfaces.Repositories;

/// <summary>
/// Repository for user persistance 
/// All data are normalized before comparisions
/// </summary>
public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string mail, CancellationToken ct);
    Task<bool> ExistsByNicknameAsync(string nickname, CancellationToken ct);
    Task<bool> ExistsByPublicNameAsync(string publicName, CancellationToken ct);
    Task<bool> ExistsByNipAsync(string nip, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
}