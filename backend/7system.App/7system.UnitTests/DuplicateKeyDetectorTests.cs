using _7system.Infrastructure.Persistence;

namespace _7system.UnitTests;

public sealed class DuplicateKeyDetectorTests
{
    [Theory]
    [InlineData(2601)]
    [InlineData(2627)]
    public void IsDuplicateKeyNumber_ReturnsTrue_ForUniqueViolations(int sqlErrorNumber)
    {
        Assert.True(DuplicateKeyDetector.IsDuplicateKeyNumber(sqlErrorNumber));
    }

    [Theory]
    [InlineData(8152)]
    [InlineData(2628)]
    [InlineData(547)]
    public void IsDuplicateKeyNumber_ReturnsFalse_ForOtherErrors(int sqlErrorNumber)
    {
        Assert.False(DuplicateKeyDetector.IsDuplicateKeyNumber(sqlErrorNumber));
    }

    [Fact]
    public void IsDuplicateKey_ReturnsFalse_ForUnrelatedException()
    {
        Assert.False(DuplicateKeyDetector.IsDuplicateKey(new InvalidOperationException("boom")));
    }
}
