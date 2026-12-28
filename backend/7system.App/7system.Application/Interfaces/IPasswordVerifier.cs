namespace _7system.Application.Interfaces;

public interface IPasswordVerifier
{
    bool Verify(string password, string storedPasswordHash);
}
