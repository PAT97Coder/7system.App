using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Domain.Entities;

namespace _7system.Application.Services;

public sealed class GroupUserService(IGroupUserRepository repository) : IGroupUserService
{
    public async Task<PagedResult<GroupUserDto>?> GetAllAsync(int groupId, string? search, PaginationRequest pagination, CancellationToken cancellationToken = default)
    {
        ValidateGroupId(groupId);
        if (!await repository.GroupExistsAsync(groupId, cancellationToken))
            return null;
        return await repository.GetAllAsync(groupId, search, pagination.Normalize(), cancellationToken);
    }

    public Task<GroupUserDto?> GetByUserIdAsync(int groupId, string userId, CancellationToken cancellationToken = default)
    {
        ValidateGroupId(groupId);
        return repository.GetByUserIdAsync(groupId, userId.Trim(), cancellationToken);
    }

    public async Task<GroupUserDto> CreateAsync(int groupId, CreateGroupUserRequest request, CancellationToken cancellationToken = default)
    {
        ValidateGroupId(groupId);
        var userId = await ValidateRequestAsync(groupId, request.UserId, null, cancellationToken);
        var membership = await repository.AddAsync(new DmGroupUser { IdGroup = groupId, IdUser = userId }, cancellationToken);

        // Read-back sau insert: nếu không đọc được bản ghi vừa tạo thì dữ liệu không nhất quán,
        // trả lỗi rõ ràng thay vì để null lọt xuống controller.
        var created = await repository.GetByUserIdAsync(groupId, membership.IdUser, cancellationToken);
        if (created is null)
            throw new ValidationException("Không thể đọc lại thành viên vừa thêm vào nhóm.");

        return created;
    }

    public async Task<GroupUserDto?> UpdateAsync(int groupId, string userId, UpdateGroupUserRequest request, CancellationToken cancellationToken = default)
    {
        ValidateGroupId(groupId);
        var membership = await repository.GetByUserIdAsync(groupId, userId.Trim(), cancellationToken);
        if (membership is null)
            return null;
        var normalizedUserId = await ValidateRequestAsync(groupId, request.UserId, membership.Id, cancellationToken);
        await repository.UpdateAsync(new DmGroupUser { Id = membership.Id, IdGroup = groupId, IdUser = normalizedUserId }, cancellationToken);
        return await repository.GetByUserIdAsync(groupId, normalizedUserId, cancellationToken);
    }

    public Task<bool> DeleteAsync(int groupId, string userId, CancellationToken cancellationToken = default)
    {
        ValidateGroupId(groupId);
        return repository.DeleteAsync(groupId, userId.Trim(), cancellationToken);
    }

    private static void ValidateGroupId(int groupId)
    {
        if (groupId <= 0)
            throw new ValidationException("Id nhóm không hợp lệ.");
    }

    private async Task<string> ValidateRequestAsync(int groupId, string userId, int? excludeId, CancellationToken cancellationToken)
    {
        if (!await repository.GroupExistsAsync(groupId, cancellationToken))
            throw new ValidationException("Nhóm không tồn tại.");
        if (string.IsNullOrWhiteSpace(userId))
            throw new ValidationException("UserId không được để trống.");
        var normalizedUserId = userId.Trim();
        if (!await repository.UserExistsAsync(normalizedUserId, cancellationToken))
            throw new ValidationException("User không tồn tại.");
        if (await repository.MembershipExistsAsync(groupId, normalizedUserId, excludeId, cancellationToken))
            throw new ConflictException("User đã thuộc nhóm.");
        return normalizedUserId;
    }
}
