using E.Commerce.Application.Common;
using E.Commerce.Domain.Contract;
using E.Commerce.Domain.Entities.Identity;
using E.Commerce.Infrastructure.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.DataSeeding
{
    public class IdentityDataSeeder(
        StoreIdentityDbContext context,
         UserManager<ApplicationUser> userManager,
         RoleManager<IdentityRole> roleManager,
         ILogger<IdentityDataSeeder> logger
        ) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigration = await context.Database.GetPendingMigrationsAsync();
                if (pendingMigration.Any())
                {
                    await context.Database.MigrateAsync();
                }

                if (!await roleManager.Roles.AnyAsync())
                {
                    await roleManager.CreateAsync(new IdentityRole("Admine"));
                    await roleManager.CreateAsync(new IdentityRole("SuberAdmine"));

                }

                if (!await userManager.Users.AnyAsync())
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = "admin",
                        UserName = "admin",
                        Email = "admin@system.com",
                        PhoneNumber = "12345678900"
                    };

                    var result = await userManager.CreateAsync(admin, "P@ssW0rd");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(admin, "Admin");
                    }
                    else
                    {
                        var errors = string.Join(",\n", result.Errors.Select(e => e.Description));
                        logger.LogWarning($"can not seed defult admin {errors}");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
            }
        
        }
    }
}
