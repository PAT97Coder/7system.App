namespace _7system.Application.Common.Models;

public sealed class PaginationRequest
{
    public const int MaxPageSize = 100;

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;

    public PaginationRequest Normalize() => new()
    {
        Page = Math.Max(Page, 1),
        PageSize = Math.Clamp(PageSize, 1, MaxPageSize)
    };

    /// <summary>Số bản ghi cần bỏ qua, tính bằng long để không tràn số khi Page rất lớn.</summary>
    public long Skip() => (long)(Page - 1) * PageSize;
}
