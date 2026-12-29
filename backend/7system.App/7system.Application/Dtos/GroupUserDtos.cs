using System.ComponentModel.DataAnnotations;

namespace _7system.Application.DTOs;

public record GroupUserDto(
    int Id,
    int GroupId,
    string UserId,
    string? UserDisplayName,
    string? UserDisplayNameVn
);

public class CreateGroupUserRequest
{
    [Required]
    [MaxLength(10)]
    public string UserId { get; set; } = null!;
}

public class UpdateGroupUserRequest : CreateGroupUserRequest
{
}
