using _7system.Application.Common.Models;
using _7system.Domain.Entities;

namespace _7system.Application.Interfaces;

public interface IGroupRepository
{
    Task<PagedResult<DmGroup>> GetAllAsync(string? idDept, string? search, PaginationRequest pagination, CancellationToken ct = default);
    Task<DmGroup?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> DepartmentExistsAsync(string idDept, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, int>> GetUserCountsAsync(IReadOnlyCollection<int> groupIds, CancellationToken ct = default);
    Task<int> GetUserCountAsync(int groupId, CancellationToken ct = default);
    Task<bool> HasUsersAsync(int groupId, CancellationToken ct = default);
    Task<DmGroup> AddAsync(DmGroup group, CancellationToken ct = default);
    Task UpdateAsync(DmGroup group, CancellationToken ct = default);
    Task DeleteAsync(DmGroup group, CancellationToken ct = default);
}
