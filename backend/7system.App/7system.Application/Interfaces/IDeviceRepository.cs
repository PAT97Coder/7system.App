using _7system.Application.Common.Models;
using _7system.Domain.Entities;

namespace _7system.Application.Interfaces;

public interface IDeviceRepository
{
    Task<PagedResult<Dt319Device>> GetAllAsync(int? idGroup, bool? isActive, string? search, PaginationRequest pagination, CancellationToken ct = default);
    /// <summary>Đọc thiết bị phục vụ truy vấn chỉ đọc: không theo dõi thay đổi.</summary>
    Task<Dt319Device?> GetByIdAsync(long id, CancellationToken ct = default);

    /// <summary>Đọc thiết bị để cập nhật hoặc xóa: entity được theo dõi bởi change tracker.</summary>
    Task<Dt319Device?> GetTrackedByIdAsync(long id, CancellationToken ct = default);
    Task<bool> ExistsByCodeAsync(string deviceCode, long? excludeId = null, CancellationToken ct = default);
    Task<bool> UserExistsAsync(string userId, CancellationToken ct = default);
    Task<bool> GroupExistsAsync(int groupId, CancellationToken ct = default);
    Task<Dt319Device> AddAsync(Dt319Device device, CancellationToken ct = default);
    Task UpdateAsync(Dt319Device device, CancellationToken ct = default);
    Task DeleteAsync(Dt319Device device, CancellationToken ct = default);
}
