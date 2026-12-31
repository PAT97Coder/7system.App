using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Domain.Entities;

namespace _7system.Application.Services;

/// <summary>Xử lý nghiệp vụ CRUD cho thiết bị dt319_Device.</summary>
public sealed class DeviceService(IDeviceRepository deviceRepository) : IDeviceService
{
    public async Task<PagedResult<DeviceDto>> GetAllAsync(
        int? idGroup,
        bool? isActive,
        string? search,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        pagination = pagination.Normalize();
        var result = await deviceRepository.GetAllAsync(idGroup, isActive, search, pagination, cancellationToken);
        return result.Map(MapToDto);
    }

    public async Task<DeviceDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var device = await deviceRepository.GetByIdAsync(id, cancellationToken);
        return device is null ? null : MapToDto(device);
    }

    public async Task<DeviceDto> CreateAsync(
        CreateDeviceRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request);
        var code = request.DeviceCode.Trim();
        if (await deviceRepository.ExistsByCodeAsync(code, null, cancellationToken))
            throw new ConflictException($"Mã thiết bị '{code}' đã tồn tại.");

        if (!await deviceRepository.GroupExistsAsync(request.IdGroup, cancellationToken))
            throw new ValidationException("Nhóm không tồn tại.");

        if (!string.IsNullOrWhiteSpace(request.ManagerUserId)
            && !await deviceRepository.UserExistsAsync(request.ManagerUserId.Trim(), cancellationToken))
            throw new ValidationException("Người quản lý không tồn tại.");

        var now = DateTime.UtcNow;
        var device = new Dt319Device
        {
            CreatedAt = now,
            UpdatedAt = now,
            IsActive = request.IsActive
        };
        ApplyRequest(device, request, code);

        var created = await deviceRepository.AddAsync(device, cancellationToken);
        return MapToDto(created);
    }

    public async Task<DeviceDto?> UpdateAsync(
        long id,
        UpdateDeviceRequest request,
        CancellationToken cancellationToken = default)
    {
        var device = await deviceRepository.GetTrackedByIdAsync(id, cancellationToken);
        if (device is null)
            return null;

        ValidateRequest(request);
        var code = request.DeviceCode.Trim();
        if (await deviceRepository.ExistsByCodeAsync(code, id, cancellationToken))
        {
            throw new ConflictException($"Mã thiết bị '{code}' đã tồn tại.");
        }

        if (!await deviceRepository.GroupExistsAsync(request.IdGroup, cancellationToken))
            throw new ValidationException("Nhóm không tồn tại.");

        if (!string.IsNullOrWhiteSpace(request.ManagerUserId)
            && !await deviceRepository.UserExistsAsync(request.ManagerUserId.Trim(), cancellationToken))
            throw new ValidationException("Người quản lý không tồn tại.");

        var isActive = request.IsActive ?? device.IsActive;
        ApplyRequest(device, request, code);
        device.IsActive = isActive;
        device.UpdatedAt = DateTime.UtcNow;

        await deviceRepository.UpdateAsync(device, cancellationToken);
        return MapToDto(device);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var device = await deviceRepository.GetTrackedByIdAsync(id, cancellationToken);
        if (device is null)
            return false;

        await deviceRepository.DeleteAsync(device, cancellationToken);
        return true;
    }

    // Áp dụng dữ liệu từ request vào entity dùng chung cho cả tạo mới và cập nhật.
    private static void ValidateRequest(DeviceRequestBase request)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceCode) || string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("Mã thiết bị và tên thiết bị không được để trống.");

        if (request.LastInspectionDate.HasValue
            && request.NextInspectionDate.HasValue
            && request.NextInspectionDate < request.LastInspectionDate)
            throw new ValidationException("Ngày kiểm tra tiếp theo không được trước ngày kiểm tra gần nhất.");
    }

    private static void ApplyRequest(Dt319Device device, DeviceRequestBase request, string normalizedCode)
    {
        device.DeviceCode = normalizedCode;
        device.Name = request.Name.Trim();
        device.NameVn = string.IsNullOrWhiteSpace(request.NameVn) ? null : request.NameVn.Trim();
        device.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
        device.LocationVn = string.IsNullOrWhiteSpace(request.LocationVn) ? null : request.LocationVn.Trim();
        device.IdGroup = request.IdGroup;
        device.ManagerUserId = string.IsNullOrWhiteSpace(request.ManagerUserId) ? null : request.ManagerUserId.Trim();
        device.InspectionCycleType = request.InspectionCycleType;
        device.LastInspectionDate = request.LastInspectionDate;
        device.NextInspectionDate = request.NextInspectionDate;
    }

    private static DeviceDto MapToDto(Dt319Device d) => new(
        d.Id,
        d.DeviceCode,
        d.Name,
        d.NameVn,
        d.Location,
        d.LocationVn,
        d.IdGroup,
        d.ManagerUserId,
        d.InspectionCycleType,
        d.LastInspectionDate,
        d.NextInspectionDate,
        d.IsActive,
        d.CreatedAt,
        d.UpdatedAt
    );
}
