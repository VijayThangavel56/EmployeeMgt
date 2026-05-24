using EmployeeMgt.Domain.Entites;
using EmployeeMgt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMgt.Infrastructure.Persistence
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<Employee>().ToTable("Employee")
                   .Property(e => e.Salary)
                   .HasPrecision(18, 2);

            builder.Entity<Employee>().Property(e => e.HireDate).HasColumnType("datetime2");
            builder.Entity<Employee>().Property(e => e.CreatedDate).HasColumnType("datetime2");
            builder.Entity<Employee>().Property(e => e.UpdatedDate).HasColumnType("datetime2");

            builder.Entity<Employee>()
                    .HasOne(e => e.Department)
                    .WithMany(d => d.Employees)
                    .HasForeignKey(e => e.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Employee>()
                    .HasOne(e => e.Company)
                    .WithMany(c => c.Employees)
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Company>().ToTable("Company");
            builder.Entity<Department>().ToTable("Department");
            builder.Entity<RolePermission>()
                   .HasOne(rp => rp.Permission)
                   .WithMany(p => p.RolePermissions)
                   .HasForeignKey(rp => rp.PermissionId)
                   .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
