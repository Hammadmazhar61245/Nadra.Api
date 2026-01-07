using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nadra.Api.Entities;

namespace Nadra.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Citizen> Citizens => Set<Citizen>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<CitizenUpdateRequest> CitizenUpdateRequests => Set<CitizenUpdateRequest>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Citizen>(e =>
            {
                e.HasIndex(x => x.CNIC).IsUnique();
                e.Property(x => x.CNIC).HasMaxLength(13);
                e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
                e.Property(x => x.FatherName).HasMaxLength(150).IsRequired();
                e.Property(x => x.Gender).HasMaxLength(20).IsRequired();
                e.Property(x => x.Address).HasMaxLength(300).IsRequired();
                e.Property(x => x.MaritalStatus).HasMaxLength(20).IsRequired();
                e.Property(x => x.Nationality).HasMaxLength(50).IsRequired();
            });

            builder.Entity<Department>(e =>
            {
                e.Property(x => x.DepartmentName).HasMaxLength(100).IsRequired();
                e.Property(x => x.DepartmentType).HasMaxLength(50).IsRequired();
            });

            builder.Entity<CitizenUpdateRequest>(e =>
            {
                e.Property(x => x.RequestedField).HasMaxLength(100).IsRequired();
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            });
        }
    }
}
