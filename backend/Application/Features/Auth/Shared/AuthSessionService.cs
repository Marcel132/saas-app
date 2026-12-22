using backend.Domain.Entities;
using backend.Domain.Interfaces;
using backend.Domain.Interfaces.Features;
using backend.Domain.Interfaces.Repositories;

namespace backend.Application.Features.Auth.Shared;

public class AuthSessionService : IAuthSessionService
{
  private readonly ISessionRepository _sessionRepository;
  private readonly ISessionQueryRepository _sessionQueryRepository;
  private readonly ITokenHasher _hasher;
  private readonly IUnitOfWork _unitOfWork;

  public AuthSessionService(
    ISessionRepository sessionRepository,
    ISessionQueryRepository sessionQueryRepository,
    ITokenHasher hasher,
    IUnitOfWork unitOfWork
  )
  {
    _sessionRepository = sessionRepository;
    _sessionQueryRepository = sessionQueryRepository;
    _hasher = hasher;
    _unitOfWork = unitOfWork;
  }
  
  public async Task<Session> CreateSessionAsync(
    Guid userId,
    string refreshToken,
    string deviceIp,
    string userAgent,
    CancellationToken ct
  )
  {
    var refreshTokenHash = ValidateAndHashToken(refreshToken);

    var session = Session.Create(
      userId,
      refreshTokenHash,
      userAgent,
      deviceIp
    );

    await _sessionRepository.AddAsync(session, ct);
    await _unitOfWork.SaveChangesAsync(ct);

    return session;
  }

  // ! Do not touch saveChangesAync
  // ! direct use in other functions
  public async Task RevokeAllSessionsAsync(Guid userId, long? replacedByTokenId, CancellationToken ct)
  {
    var sessions = await _sessionQueryRepository.GetAllActiveSessionsAsync(userId, ct);

    if(sessions.Count == 0)
      return;

    foreach (var session in sessions)
    {
      session.RevokeSession(replacedByTokenId);
      _sessionRepository.Update(session);
    }
    await _unitOfWork.SaveChangesAsync(ct);
  }

  public async Task<Session?> GetSessionByRefreshTokenAsync(string refreshToken, CancellationToken ct)
  {
    var refreshTokenHash = ValidateAndHashToken(refreshToken);
    return await _sessionQueryRepository.GetSessionByRefreshTokenAsync(refreshTokenHash, ct);
  }
  public async Task RevokeSessionByIdAsync(Guid userId, long sessionId, long? replacedByTokenId, CancellationToken ct)
  {
    var session = await _sessionQueryRepository.GetSessionByUserAndIdAsync(userId, sessionId, ct)
      ?? throw new SessionNotFoundAppException();

    session.RevokeSession(replacedByTokenId);
    _sessionRepository.Update(session);
    await _unitOfWork.SaveChangesAsync(ct);
  }
  public async Task RevokeActiveSessionAsync(string refreshToken, long? replacedByTokenId, CancellationToken ct)
  {
    var refreshTokenHash = ValidateAndHashToken(refreshToken);
    var session = await _sessionQueryRepository.GetSessionByRefreshTokenAsync(refreshTokenHash, ct);

    if (session is null)
      return;

    session.RevokeSession(replacedByTokenId);
    _sessionRepository.Update(session);
    await _unitOfWork.SaveChangesAsync(ct);
  }
  public async Task<bool> TryUseRefreshTokenAsync(long sessionId, CancellationToken ct)
  {
    return await _sessionRepository.TryMarkSessionAsUsedAsync(sessionId, ct);
  }

  public async Task SetReplacedByAndRevokedAsync(long oldSessionId, long newSessionId, CancellationToken ct)
  {
    await _sessionRepository.SetReplacedByAndRevokedAsync(oldSessionId, newSessionId, ct);
  }

  private string ValidateAndHashToken(string token)
  {
    if (string.IsNullOrWhiteSpace(token))
      throw new BadRequestAppException("Token is empty");
    
    return _hasher.HashToken(token);
  }
}
