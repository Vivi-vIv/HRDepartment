using HRDepartment.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HRDepartment.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<StaffMovement> StaffMovements => Set<StaffMovement>();
    public DbSet<VacationType> VacationTypes => Set<VacationType>();
    public DbSet<Vacation> Vacations => Set<Vacation>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Role>(e =>
        {
            e.ToTable("HR_Roles");
            e.HasKey(x => x.RoleId);
            e.Property(x => x.RoleId).ValueGeneratedNever();
            e.Property(x => x.RoleName).HasMaxLength(50).IsRequired();
        });

        mb.Entity<User>(e =>
        {
            e.ToTable("HR_Users");
            e.HasKey(x => x.UserId);
            e.Property(x => x.Login).HasMaxLength(50).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(100).IsRequired();
            e.HasOne(x => x.Role).WithMany(r => r.Users)
                .HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Position>(e =>
        {
            e.ToTable("HR_Positions");
            e.HasKey(x => x.PositionId);
            e.Property(x => x.Title).HasMaxLength(100).IsRequired();
            e.Property(x => x.Salary).HasColumnType("decimal(10,2)");
            e.Property(x => x.Requirements).HasMaxLength(500);
        });

        mb.Entity<Employee>(e =>
        {
            e.ToTable("HR_Employees");
            e.HasKey(x => x.EmployeeId);
            e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            e.Property(x => x.BirthDate).HasColumnType("date");
            e.Property(x => x.PassportNumber).HasColumnType("char(10)").IsRequired();
            e.Property(x => x.Address).HasMaxLength(250).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(12).IsRequired();
            e.Property(x => x.Education).HasMaxLength(50).IsRequired();
        });

        mb.Entity<StaffMovement>(e =>
        {
            e.ToTable("HR_StaffMovements");
            e.HasKey(x => x.MovementId);
            e.Property(x => x.MovementType).HasMaxLength(20).IsRequired();
            e.Property(x => x.MovementDate).HasColumnType("date");
            e.Property(x => x.Reason).HasMaxLength(250).IsRequired();
            e.HasOne(x => x.Employee).WithMany(p => p.Movements)
                .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Position).WithMany(p => p.Movements)
                .HasForeignKey(x => x.PositionId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<VacationType>(e =>
        {
            e.ToTable("HR_VacationTypes");
            e.HasKey(x => x.VacationTypeId);
            e.Property(x => x.TypeName).HasMaxLength(100).IsRequired();
        });

        mb.Entity<Vacation>(e =>
        {
            e.ToTable("HR_Vacations");
            e.HasKey(x => x.VacationId);
            e.Property(x => x.StartDate).HasColumnType("date");
            e.Property(x => x.EndDate).HasColumnType("date");
            e.HasOne(x => x.Employee).WithMany(p => p.Vacations)
                .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.VacationType).WithMany(p => p.Vacations)
                .HasForeignKey(x => x.VacationTypeId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
