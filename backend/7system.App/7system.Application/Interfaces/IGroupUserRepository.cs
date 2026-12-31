using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Domain.Entities;

namespace _7system.Application.Interfaces;

public interface IGroupUserRepository
{
    Task<bool> GroupExistsAsync(int groupId, CancellationToken cancellationToken = default);
    Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> MembershipExistsAsync(int groupId, string userId, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<PagedResult<GroupUserDto>> GetAllAsync(int groupId, string? search, PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<GroupUserDto?> GetByUserIdAsync(int groupId, string userId, CancellationToken cancellationToken = default);
    Task<DmGroupUser> AddAsync(DmGroupUser membership, CancellationToken cancellationToken = default);
    Task UpdateAsync(DmGroupUser membership, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int groupId, string userId, CancellationToken cancellationToken = default);
}
