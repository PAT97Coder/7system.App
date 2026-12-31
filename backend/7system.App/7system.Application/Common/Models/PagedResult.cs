namespace _7system.Application.Common.Models;

public sealed class PagedResult<T>
{
    public IReadOnlyCollection<T> Items { get; init; } = [];

    public int PageIndex { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }

    public PagedResult<TResult> Map<TResult>(Func<T, TResult> map) => new()
    {
        Items = Items.Select(map).ToArray(),
        PageIndex = PageIndex,
        PageSize = PageSize,
        TotalCount = TotalCount,
        TotalPages = TotalPages
    };
}
