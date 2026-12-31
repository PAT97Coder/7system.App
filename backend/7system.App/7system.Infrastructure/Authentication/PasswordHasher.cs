using _7system.Application.Interfaces;
using Microsoft.Extensions.Logging;
using SevenSystemHelper;

namespace _7system.Infrastructure.Auth;

public sealed class PasswordHasher(ILogger<PasswordHasher> logger) : IPasswordVerifier
{
    public bool Verify(string password, string storedSecondaryPassword)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedSecondaryPassword))
            return false;

        try
        {
            return PasswordHelper.CheckPassword(password, storedSecondaryPassword);
        }
        catch (Exception exception)
        {
            // Do not log the password or stored hash.
            logger.LogError(
                exception,
                "Password verification failed unexpectedly; the stored credential may be malformed");

            return false;
        }
    }
}
