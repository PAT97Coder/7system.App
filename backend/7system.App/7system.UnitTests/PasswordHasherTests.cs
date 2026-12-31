using _7system.Infrastructure.Auth;
using Microsoft.Extensions.Logging.Abstractions;

namespace _7system.UnitTests;

public sealed class PasswordHasherTests
{
    [Theory]
    [InlineData("", "stored")]
    [InlineData("   ", "stored")]
    [InlineData("password", "")]
    [InlineData("password", "   ")]
    public void Verify_returns_false_for_blank_input(string password, string storedHash)
    {
        var hasher = new PasswordHasher(NullLogger<PasswordHasher>.Instance);

        Assert.False(hasher.Verify(password, storedHash));
    }

    [Fact]
    public void Verify_returns_false_for_invalid_hash_without_throwing()
    {
        var hasher = new PasswordHasher(NullLogger<PasswordHasher>.Instance);

        Assert.False(hasher.Verify("password", "not-a-valid-hash"));
    }
}
