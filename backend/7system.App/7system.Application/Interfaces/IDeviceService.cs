using _7system.Application.Common.Models;
using _7system.Application.DTOs;

namespace _7system.Application.Interfaces;

/// <summary>Định nghĩa nghiệp vụ quản lý thiết bị (dt319_Device).</summary>
public interface IDeviceService
{
    Task<PagedResult<DeviceDto>> GetAllAsync(int? idGroup, bool? isActive, string? search, PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<DeviceDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<DeviceDto> CreateAsync(CreateDeviceRequest request, CancellationToken cancellationToken = default);
    Task<DeviceDto?> UpdateAsync(long id, UpdateDeviceRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
