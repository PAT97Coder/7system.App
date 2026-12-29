using System.ComponentModel.DataAnnotations;

namespace _7system.Application.DTOs;

/// <summary>Thông tin nhóm trả về cho client.</summary>
public record GroupDto(
    int Id,
    string DisplayName,
    string? DisplayNameVn,
    string? Describe,
    int Prioritize,
    string? IdDept,
    int UserCount
);

/// <summary>Dữ liệu đầu vào khi tạo mới nhóm.</summary>
public class CreateGroupRequest
{
    [Required]
    [MaxLength(32)]
    public string DisplayName { get; set; } = null!;

    [MaxLength(32)]
    public string? DisplayNameVn { get; set; }

    [MaxLength(128)]
    public string? Describe { get; set; }

    public int Prioritize { get; set; }

    [MaxLength(8)]
    public string? IdDept { get; set; }
}

/// <summary>Dữ liệu đầu vào khi cập nhật nhóm.</summary>
public class UpdateGroupRequest : CreateGroupRequest
{
}
