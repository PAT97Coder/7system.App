namespace _7system.Application.Common.Models;

public sealed class PaginationRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;

    public PaginationRequest Normalize() => new()
    {
        Page = Math.Max(Page, 1),
        PageSize = Math.Clamp(PageSize, 1, 100)
    };
}
