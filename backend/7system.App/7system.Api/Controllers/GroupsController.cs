using _7system.Api.Authorization;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _7system.Api.Controllers;

/// <summary>Cung cấp các endpoint CRUD quản lý nhóm.</summary>
[ApiController]
[ConventionAuthorize]
[CrudPermission("group")]
[Route("api/groups")]
public sealed class GroupsController(IGroupService groupService) : ControllerBase
{
    /// <summary>Lấy danh sách nhóm theo phòng ban và từ khóa.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? idDept,
        [FromQuery] string? search,
        [FromQuery] PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var groups = await groupService.GetAllAsync(
            idDept,
            search,
            pagination,
            cancellationToken);

        return Ok(ApiResponse<PagedResult<GroupDto>>.Success(groups));
    }

    /// <summary>Lấy thông tin chi tiết một nhóm theo Id.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var group = await groupService.GetByIdAsync(id, cancellationToken);
        if (group is null)
            return NotFound(ApiResponse<GroupDto>.Fail("Không tìm thấy nhóm."));

        return Ok(ApiResponse<GroupDto>.Success(group));
    }

    /// <summary>Tạo mới một nhóm.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateGroupRequest request,
        CancellationToken cancellationToken)
    {
        var created = await groupService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<GroupDto>.Success(created, "Tạo nhóm thành công."));
    }

    /// <summary>Cập nhật thông tin nhóm theo Id.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateGroupRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await groupService.UpdateAsync(id, request, cancellationToken);
        if (updated is null)
            return NotFound(ApiResponse<GroupDto>.Fail("Không tìm thấy nhóm."));

        return Ok(ApiResponse<GroupDto>.Success(updated, "Cập nhật nhóm thành công."));
    }

    /// <summary>Xóa nhóm theo Id.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await groupService.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound(ApiResponse<object?>.Fail("Không tìm thấy nhóm."));

        return Ok(ApiResponse<object?>.Success(null, "Xóa nhóm thành công."));
    }
}
