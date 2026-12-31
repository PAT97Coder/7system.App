namespace _7system.Application.Interfaces;

public interface IPermissionRepository
{
    Task<IReadOnlyCollection<string>> GetUserPermissionCodesAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<bool> HasPermissionAsync(
        string userId,
        string permissionCode,
        CancellationToken cancellationToken = default);
}
