using _7system.Application.Common.Models;

namespace _7system.UnitTests;

public sealed class PaginationRequestTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(-5, -10)]
    public void Normalize_clamps_page_and_page_size_to_valid_range(int page, int pageSize)
    {
        var normalized = new PaginationRequest { Page = page, PageSize = pageSize }.Normalize();

        Assert.Equal(1, normalized.Page);
        Assert.Equal(1, normalized.PageSize);
    }

    [Fact]
    public void Normalize_caps_page_size_at_maximum()
    {
        var normalized = new PaginationRequest { Page = 1, PageSize = 500 }.Normalize();

        Assert.Equal(100, normalized.PageSize);
    }

    [Fact]
    public void Normalize_keeps_page_size_at_maximum_for_extreme_page()
    {
        var normalized = new PaginationRequest { Page = int.MaxValue, PageSize = 100 }.Normalize();

        Assert.Equal(100, normalized.PageSize);
    }

    [Fact]
    public void Skip_does_not_overflow_for_extreme_page()
    {
        var pagination = new PaginationRequest { Page = int.MaxValue, PageSize = 100 }.Normalize();

        var skip = pagination.Skip();

        Assert.True(skip >= 0);
    }

    [Fact]
    public void Skip_returns_zero_for_first_page()
    {
        Assert.Equal(0, new PaginationRequest { Page = 1, PageSize = 50 }.Normalize().Skip());
    }
}
