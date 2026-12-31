namespace _7system.Domain.Entities;

public class DmGroup
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = null!;
    public string? DisplayNameVn { get; set; }
    public string? Describe { get; set; }
    public int Prioritize { get; set; }
    public string? IdDept { get; set; }
}
