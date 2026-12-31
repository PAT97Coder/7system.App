namespace _7system.Domain.Entities;

public class Dm319RolePermission
{
    public int IdRole { get; set; }
    public int IdPermission { get; set; }

    public DmRole Role { get; set; } = null!;
    public Dm319Permission Permission { get; set; } = null!;
}
