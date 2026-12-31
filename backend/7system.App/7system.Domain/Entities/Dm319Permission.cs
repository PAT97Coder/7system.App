namespace _7system.Domain.Entities;

public class Dm319Permission
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Module { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
