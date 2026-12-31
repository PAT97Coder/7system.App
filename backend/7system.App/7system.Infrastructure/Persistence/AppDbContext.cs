using _7system.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace _7system.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DmUser> DmUsers { get; set; }
    public virtual DbSet<DmGroup> DmGroups { get; set; }
    public virtual DbSet<DmGroupUser> DmGroupUsers { get; set; }
    public virtual DbSet<DmDepartment> DmDepartments { get; set; }
    public virtual DbSet<Dt319Device> Dt319Devices { get; set; }
    public virtual DbSet<DmRole> DmRoles { get; set; }
    public virtual DbSet<DmUserRole> DmUserRoles { get; set; }
    public virtual DbSet<Dm319Permission> Dm319Permissions { get; set; }
    public virtual DbSet<Dm319RolePermission> Dm319RolePermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DmUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__dm_User__3214EC07072FA804");

            entity.ToTable("dm_User", tb => tb.HasTrigger("trgAddUserToEveryoneGroup"));

            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ActualJobCode)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.Addr).HasMaxLength(128);
            entity.Property(e => e.CitizenId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("CitizenID");
            entity.Property(e => e.DisplayName).HasMaxLength(8);
            entity.Property(e => e.DisplayNameVn)
                .HasMaxLength(128)
                .HasColumnName("DisplayNameVN");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.EducationName).HasMaxLength(64);
            entity.Property(e => e.IdDepartment)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("IPAddress");
            entity.Property(e => e.JobCode)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.LastUpdate).HasColumnType("datetime");
            entity.Property(e => e.Nationality).HasMaxLength(16);
            entity.Property(e => e.Pcname)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("PCName");
            entity.Property(e => e.PhoneNum1)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNum2)
                .HasMaxLength(16)
                .IsUnicode(false);
            entity.Property(e => e.RecognizedEducation).HasMaxLength(64);
            entity.Property(e => e.SecondaryPassword)
                .HasMaxLength(64)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DmGroup>(entity =>
        {
            entity.ToTable("dm_Group");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DisplayName).HasMaxLength(32).IsRequired();
            entity.Property(e => e.DisplayNameVn).HasMaxLength(32).HasColumnName("DisplayNameVN");
            entity.Property(e => e.Describe).HasMaxLength(128);
            entity.Property(e => e.Prioritize).HasDefaultValue(0);
            entity.Property(e => e.IdDept).HasMaxLength(8).IsUnicode(false);
        });

        modelBuilder.Entity<DmGroupUser>(entity =>
        {
            entity.ToTable("dm_GroupUser");
            entity.HasKey(e => e.Id);
            // Enforce one membership per user/group at the database boundary.
            // The service pre-check remains for a clearer response in the normal path.
            entity.HasIndex(e => new { e.IdGroup, e.IdUser }).IsUnique();
            entity.Property(e => e.IdUser).HasMaxLength(10).IsUnicode(false);
        });

        modelBuilder.Entity<DmDepartment>(entity =>
        {
            entity.ToTable("dm_Departments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(4).IsUnicode(false);
            entity.Property(e => e.DisplayNameVn).HasColumnName("DisplayNameVN");
        });

        modelBuilder.Entity<Dt319Device>(entity =>
        {
            entity.ToTable("dt319_Device");
            entity.HasIndex(e => e.DeviceCode).IsUnique();
            entity.Property(e => e.DeviceCode).HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NameVn).HasMaxLength(255).HasColumnName("NameVN");
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.LocationVn).HasMaxLength(255).HasColumnName("LocationVN");
            entity.Property(e => e.ManagerUserId).HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
