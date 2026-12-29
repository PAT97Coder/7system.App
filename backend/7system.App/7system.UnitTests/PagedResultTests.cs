using _7system.Application.Common.Models;

namespace _7system.UnitTests;

public sealed class PagedResultTests
{
    [Fact]
    public void Map_PreservesPaginationMetadataAndMapsItems()
    {
        var source = new PagedResult<int>
        {
            Items = [1, 2],
            PageIndex = 2,
            PageSize = 10,
            TotalCount = 15,
            TotalPages = 2
        };

        var result = source.Map(number => number.ToString());

        Assert.Equal(new[] { "1", "2" }, result.Items);
        Assert.Equal(2, result.PageIndex);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(15, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }
}
