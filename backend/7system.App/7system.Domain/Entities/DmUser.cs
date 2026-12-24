using System;
using System.Collections.Generic;

namespace _7system.Domain.Entities;

public partial class DmUser
{
    public string Id { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? SecondaryPassword { get; set; }

    public DateOnly DateCreate { get; set; }

    public string? IdDepartment { get; set; }

    public string? DisplayNameVn { get; set; }

    public DateOnly? Dob { get; set; }

    public string? CitizenId { get; set; }

    public string? Nationality { get; set; }

    public string? JobCode { get; set; }

    public string? Pcname { get; set; }

    public string? Ipaddress { get; set; }

    public string? Addr { get; set; }

    public string? PhoneNum1 { get; set; }

    public string? PhoneNum2 { get; set; }

    public int? Status { get; set; }

    public bool? Sex { get; set; }

    public string? ActualJobCode { get; set; }

    public DateTime? LastUpdate { get; set; }

    public DateOnly? ResignPlan { get; set; }

    public string? RecognizedEducation { get; set; }

    public DateOnly? ResignDate { get; set; }

    public DateOnly? JobEffectiveDate { get; set; }

    public string? EducationName { get; set; }
}
