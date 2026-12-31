using _7system.Application.Common.Models;
using _7system.Domain.Entities;

namespace _7system.Application.Interfaces;

public interface IGroupRepository
{
    Task<PagedResult<DmGroup>> GetAllAsync(string? idDept, string? search, PaginationRequest pagination, CancellationToken ct = default);
    /// <summary>Đọc nhóm phục vụ truy vấn chỉ đọc: không theo dõi thay đổi.</summary>
    Task<DmGroup?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Đọc nhóm để cập nhật hoặc xóa: entity được theo dõi bởi change tracker.</summary>
    Task<DmGroup?> GetTrackedByIdAsync(int id, CancellationToken ct = default);
    Task<bool> DepartmentExistsAsync(string idDept, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, int>> GetUserCountsAsync(IReadOnlyCollection<int> groupIds, CancellationToken ct = default);
    Task<int> GetUserCountAsync(int groupId, CancellationToken ct = default);
    Task<bool> HasUsersAsync(int groupId, CancellationToken ct = default);
    Task<DmGroup> AddAsync(DmGroup group, CancellationToken ct = default);
    Task UpdateAsync(DmGroup group, CancellationToken ct = default);
    Task DeleteAsync(DmGroup group, CancellationToken ct = default);
}
