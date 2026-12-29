using _7system.Application.Common.Models;
using _7system.Application.DTOs;

namespace _7system.Application.Interfaces;

public interface IGroupService
{
    Task<PagedResult<GroupDto>> GetAllAsync(string? idDept, string? search, PaginationRequest pagination, CancellationToken ct = default);
    Task<GroupDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<GroupDto> CreateAsync(CreateGroupRequest request, CancellationToken ct = default);
    Task<GroupDto?> UpdateAsync(int id, UpdateGroupRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
