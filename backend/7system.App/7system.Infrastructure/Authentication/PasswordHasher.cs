using _7system.Application.Interfaces;
using SevenSystemHelper;

namespace _7system.Infrastructure.Auth;

public sealed class PasswordHasher : IPasswordVerifier
{
    public bool Verify(string password, string storedSecondaryPassword)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedSecondaryPassword))
            return false;

        try
        {
            return PasswordHelper.CheckPassword(password, storedSecondaryPassword);
        }
        catch
        {
            return false;
        }
    }
}
