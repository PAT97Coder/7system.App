namespace _7system.Application.Interfaces;

/// <summary>Mô tả một quyền được phát hiện từ metadata của endpoint.</summary>
public sealed record PermissionDefinition(string Code, string Module);

/// <summary>
/// Đồng bộ các quyền được phát hiện từ metadata endpoint vào cơ sở dữ liệu.
/// Thực thi phải idempotent: chạy lại nhiều lần không được tạo bản ghi trùng.
/// </summary>
public interface IPermissionSynchronizer
{
    Task SynchronizeAsync(
        IReadOnlyCollection<PermissionDefinition> permissions,
        CancellationToken cancellationToken = default);
}
