using _7system.Api.Authorization;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _7system.Api.Controllers;

/// <summary>Cung cấp các endpoint CRUD quản lý thiết bị thuộc module 319.</summary>
[ApiController]
[ConventionAuthorize]
[CrudPermission("device")]
[Route("api/319/devices")]
public class DevicesController(IDeviceService deviceService) : ControllerBase
{
    /// <summary>Lấy danh sách thiết bị theo bộ lọc nhóm, trạng thái và từ khóa.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? idGroup,
        [FromQuery] bool? isActive,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var devices = await deviceService.GetAllAsync(
            idGroup,
            isActive,
            search,
            new PaginationRequest { Page = page, PageSize = pageSize },
            cancellationToken);
        return Ok(ApiResponse<PagedResult<DeviceDto>>.Success(devices));
    }

    /// <summary>Lấy thông tin chi tiết một thiết bị theo Id.</summary>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var device = await deviceService.GetByIdAsync(id, cancellationToken);
        if (device is null)
            return NotFound(ApiResponse<DeviceDto>.Fail("Không tìm thấy thiết bị."));

        return Ok(ApiResponse<DeviceDto>.Success(device));
    }

    /// <summary>Tạo mới một thiết bị.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateDeviceRequest request,
        CancellationToken cancellationToken)
    {
        var created = await deviceService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<DeviceDto>.Success(created, "Tạo thiết bị thành công."));
    }

    /// <summary>Cập nhật thông tin thiết bị theo Id.</summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateDeviceRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await deviceService.UpdateAsync(id, request, cancellationToken);
        if (updated is null)
            return NotFound(ApiResponse<DeviceDto>.Fail("Không tìm thấy thiết bị."));

        return Ok(ApiResponse<DeviceDto>.Success(updated, "Cập nhật thiết bị thành công."));
    }

    /// <summary>Xóa thiết bị theo Id.</summary>
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var deleted = await deviceService.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound(ApiResponse<object?>.Fail("Không tìm thấy thiết bị."));

        return Ok(ApiResponse<object?>.Success(null, "Xóa thiết bị thành công."));
    }
}
