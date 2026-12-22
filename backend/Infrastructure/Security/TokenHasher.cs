using System.Security.Cryptography;
using System.Text;
using backend.Domain.Interfaces;

namespace backend.Infrastructure.Security;

public class TokenHasher : ITokenHasher
{
  public string HashToken(string token)
  {
    var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
    return Convert.ToHexString(bytes).ToLower();
  }
}


