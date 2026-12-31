using _7system.Api.Authorization;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace _7system.Api.Controllers;

/// <summary>Cung cấp các endpoint quản lý thành viên trong một nhóm.</summary>
[ApiController]
[ConventionAuthorize]
[CrudPermission("group_member")]
[Route("api/groups/{groupId:int}/users")]
public sealed class GroupUsersController(IGroupUserService service) : ControllerBase
{
    /// <summary>Lấy danh sách thành viên của nhóm theo từ khóa và phân trang.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        int groupId,
        [FromQuery] string? search,
        [FromQuery] PaginationRequest pagination,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(groupId, search, pagination, cancellationToken);
        return result is null
            ? NotFound(ApiResponse<object?>.Fail("Không tìm thấy nhóm."))
            : Ok(ApiResponse<PagedResult<GroupUserDto>>.Success(result));
    }

    /// <summary>Lấy thông tin một thành viên trong nhóm.</summary>
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetByUserId(int groupId, string userId, CancellationToken cancellationToken)
    {
        var result = await service.GetByUserIdAsync(groupId, userId, cancellationToken);
        return result is null
            ? NotFound(ApiResponse<GroupUserDto>.Fail("Không tìm thấy thành viên trong nhóm."))
            : Ok(ApiResponse<GroupUserDto>.Success(result));
    }

    /// <summary>Thêm một user vào nhóm.</summary>
    [PermissionAction("add")]
    [HttpPost]
    public async Task<IActionResult> Create(int groupId, CreateGroupUserRequest request, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(groupId, request, cancellationToken);
        return CreatedAtAction(nameof(GetByUserId), new { groupId, userId = result.UserId }, ApiResponse<GroupUserDto>.Success(result, "Thêm user vào nhóm thành công."));
    }

    /// <summary>Đổi user mà membership này trỏ tới.</summary>
    [HttpPut("{userId}")]
    public async Task<IActionResult> Update(int groupId, string userId, UpdateGroupUserRequest request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(groupId, userId, request, cancellationToken);
        return result is null
            ? NotFound(ApiResponse<GroupUserDto>.Fail("Không tìm thấy thành viên trong nhóm."))
            : Ok(ApiResponse<GroupUserDto>.Success(result, "Cập nhật thành viên thành công."));
    }

    /// <summary>Loại bỏ một user khỏi nhóm.</summary>
    [PermissionAction("remove")]
    [HttpDelete("{userId}")]
    public async Task<IActionResult> Delete(int groupId, string userId, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(groupId, userId, cancellationToken);
        return deleted
            ? Ok(ApiResponse<object?>.Success(null, "Xóa thành viên khỏi nhóm thành công."))
            : NotFound(ApiResponse<object?>.Fail("Không tìm thấy thành viên trong nhóm."));
    }
}
