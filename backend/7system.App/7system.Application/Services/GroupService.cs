using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Domain.Entities;

namespace _7system.Application.Services;

/// <summary>Xử lý nghiệp vụ CRUD cho nhóm dm_Group.</summary>
public sealed class GroupService(IGroupRepository groupRepository) : IGroupService
{
    public async Task<PagedResult<GroupDto>> GetAllAsync(
        string? idDept,
        string? search,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        pagination = pagination.Normalize();
        var result = await groupRepository.GetAllAsync(
            idDept,
            search,
            pagination,
            cancellationToken);

        var groupIds = result.Items.Select(group => group.Id).ToArray();
        var userCounts = await groupRepository.GetUserCountsAsync(groupIds, cancellationToken);

        return result.Map(group => MapToDto(
            group,
            userCounts.GetValueOrDefault(group.Id)));
    }

    public async Task<GroupDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        ValidateGroupId(id);
        var group = await groupRepository.GetByIdAsync(id, cancellationToken);
        if (group is null)
            return null;

        var userCount = await groupRepository.GetUserCountAsync(id, cancellationToken);
        return MapToDto(group, userCount);
    }

    public async Task<GroupDto> CreateAsync(
        CreateGroupRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request);
        var idDept = string.IsNullOrWhiteSpace(request.IdDept) ? null : request.IdDept.Trim();
        await ValidateDepartmentAsync(idDept, cancellationToken);

        var group = new DmGroup();
        ApplyRequest(group, request, idDept);

        var created = await groupRepository.AddAsync(group, cancellationToken);
        return MapToDto(created, 0);
    }

    public async Task<GroupDto?> UpdateAsync(
        int id,
        UpdateGroupRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateGroupId(id);
        var group = await groupRepository.GetTrackedByIdAsync(id, cancellationToken);
        if (group is null)
            return null;

        ValidateRequest(request);
        var idDept = string.IsNullOrWhiteSpace(request.IdDept) ? null : request.IdDept.Trim();
        await ValidateDepartmentAsync(idDept, cancellationToken);

        ApplyRequest(group, request, idDept);
        await groupRepository.UpdateAsync(group, cancellationToken);

        var userCount = await groupRepository.GetUserCountAsync(id, cancellationToken);
        return MapToDto(group, userCount);
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        ValidateGroupId(id);
        var group = await groupRepository.GetTrackedByIdAsync(id, cancellationToken);
        if (group is null)
            return false;

        if (await groupRepository.HasUsersAsync(id, cancellationToken))
            throw new ConflictException("Không thể xóa nhóm đang có thành viên.");

        await groupRepository.DeleteAsync(group, cancellationToken);
        return true;
    }

    private async Task ValidateDepartmentAsync(
        string? idDept,
        CancellationToken cancellationToken)
    {
        if (idDept is not null
            && !await groupRepository.DepartmentExistsAsync(idDept, cancellationToken))
        {
            throw new ValidationException("Phòng ban không tồn tại.");
        }
    }

    private static void ValidateGroupId(int id)
    {
        if (id <= 0)
            throw new ValidationException("Id nhóm không hợp lệ.");
    }

    private static void ValidateRequest(CreateGroupRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName))
            throw new ValidationException("Tên nhóm không được để trống.");
    }

    private static void ApplyRequest(
        DmGroup group,
        CreateGroupRequest request,
        string? idDept)
    {
        group.DisplayName = request.DisplayName.Trim();
        group.DisplayNameVn = string.IsNullOrWhiteSpace(request.DisplayNameVn) ? null : request.DisplayNameVn.Trim();
        group.Describe = string.IsNullOrWhiteSpace(request.Describe) ? null : request.Describe.Trim();
        group.Prioritize = request.Prioritize;
        group.IdDept = idDept;
    }

    private static GroupDto MapToDto(DmGroup group, int userCount) => new(
        group.Id,
        group.DisplayName,
        group.DisplayNameVn,
        group.Describe,
        group.Prioritize,
        group.IdDept,
        userCount);
}
