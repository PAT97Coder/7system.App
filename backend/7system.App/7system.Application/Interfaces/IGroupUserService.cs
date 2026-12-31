using _7system.Application.Common.Models;
using _7system.Application.DTOs;

namespace _7system.Application.Interfaces;

public interface IGroupUserService
{
    Task<PagedResult<GroupUserDto>?> GetAllAsync(int groupId, string? search, PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<GroupUserDto?> GetByUserIdAsync(int groupId, string userId, CancellationToken cancellationToken = default);
    Task<GroupUserDto> CreateAsync(int groupId, CreateGroupUserRequest request, CancellationToken cancellationToken = default);
    Task<GroupUserDto?> UpdateAsync(int groupId, string userId, UpdateGroupUserRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int groupId, string userId, CancellationToken cancellationToken = default);
}
