namespace _7system.Domain.Entities;

public class Dt319Device
{
    public long Id { get; set; }

    public string DeviceCode { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? NameVn { get; set; }

    public string? Location { get; set; }

    public string? LocationVn { get; set; }

    public int IdGroup { get; set; }

    public string? ManagerUserId { get; set; }

    public int InspectionCycleType { get; set; }

    public DateOnly? LastInspectionDate { get; set; }

    public DateOnly? NextInspectionDate { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
