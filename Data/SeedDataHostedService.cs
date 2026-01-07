using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nadra.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Nadra.Api.Data
{
    public class SeedDataHostedService : IHostedService
    {
        private readonly IServiceProvider _services;
        public SeedDataHostedService(IServiceProvider services)
        {
            _services = services;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            string[] roles = new[] { "Admin", "DepartmentOfficer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@nadra.gov.pk";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                // For demo purposes only. Change in production.
                var result = await userManager.CreateAsync(adminUser, "Admin@12345");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed a few departments if none exist
            if (!await db.Departments.AnyAsync())
            {
                db.Departments.AddRange(
                    new Department { DepartmentName = "Union Council", DepartmentType = "Government", IsActive = true },
                    new Department { DepartmentName = "Bank", DepartmentType = "Financial", IsActive = true },
                    new Department { DepartmentName = "Police", DepartmentType = "Law Enforcement", IsActive = true }
                );
                await db.SaveChangesAsync();
            }

            // Seed a demo Department Officer user
            var officerEmail = "officer@dept.gov.pk";
            var officer = await userManager.FindByEmailAsync(officerEmail);
            if (officer == null)
            {
                officer = new IdentityUser
                {
                    UserName = officerEmail,
                    Email = officerEmail,
                    EmailConfirmed = true
                };
                var created = await userManager.CreateAsync(officer, "Officer@12345");
                if (created.Succeeded)
                {
                    await userManager.AddToRoleAsync(officer, "DepartmentOfficer");
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
