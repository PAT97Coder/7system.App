using _7system.Domain.Entities;

namespace _7system.Application.Interfaces;

public sealed record TokenResult(string AccessToken, DateTime ExpiresAtUtc);

public interface ITokenService
{
    TokenResult CreateToken(DmUser user);
}
