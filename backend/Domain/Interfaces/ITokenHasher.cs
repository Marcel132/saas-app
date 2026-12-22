namespace backend.Domain.Interfaces;

public interface ITokenHasher
{
  string HashToken(string token);
}