namespace _7system.Domain.Entities;

public class DmUserRole
{
    public int Id { get; set; }
    public string IdUser { get; set; } = null!;
    public int IdRole { get; set; }
}
