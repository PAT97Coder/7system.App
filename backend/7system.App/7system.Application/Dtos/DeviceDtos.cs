using System.ComponentModel.DataAnnotations;

namespace _7system.Application.DTOs;

/// <summary>Thông tin thiết bị trả về cho client.</summary>
public record DeviceDto(
    long Id,
    string DeviceCode,
    string Name,
    string? NameVn,
    string? Location,
    string? LocationVn,
    int IdGroup,
    string? ManagerUserId,
    int InspectionCycleType,
    DateOnly? LastInspectionDate,
    DateOnly? NextInspectionDate,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

/// <summary>
/// Các trường dùng chung giữa request tạo mới và cập nhật thiết bị.
/// Không khai báo IsActive ở đây vì ngữ nghĩa khác nhau giữa create (mặc định bật)
/// và update (null = giữ nguyên trạng thái hiện tại).
/// </summary>
public abstract class DeviceRequestBase
{
    [Required]
    [MaxLength(100)]
    public string DeviceCode { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = null!;

    [MaxLength(255)]
    public string? NameVn { get; set; }

    [MaxLength(255)]
    public string? Location { get; set; }

    [MaxLength(255)]
    public string? LocationVn { get; set; }

    [Range(1, int.MaxValue)]
    public int IdGroup { get; set; }

    [MaxLength(10)]
    public string? ManagerUserId { get; set; }

    [Range(1, 7)]
    public int InspectionCycleType { get; set; } = 1;

    public DateOnly? LastInspectionDate { get; set; }

    public DateOnly? NextInspectionDate { get; set; }
}

/// <summary>Dữ liệu đầu vào khi tạo mới thiết bị.</summary>
public class CreateDeviceRequest : DeviceRequestBase
{
    public bool IsActive { get; set; } = true;
}

/// <summary>Dữ liệu đầu vào khi cập nhật thiết bị. IsActive = null nghĩa là giữ nguyên trạng thái.</summary>
public class UpdateDeviceRequest : DeviceRequestBase
{
    public bool? IsActive { get; set; }
}
