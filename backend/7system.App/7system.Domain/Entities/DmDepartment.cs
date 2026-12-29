namespace _7system.Domain.Entities;

public class DmDepartment
{
    public string Id { get; set; } = null!;
    public string? DisplayName { get; set; }
    public string? DisplayNameVn { get; set; }
    public bool IsActive { get; set; }
}
