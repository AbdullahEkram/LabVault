using LabVault.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LabVault.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            await context.Database.EnsureCreatedAsync();

            // 1. Create Admin and User roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed one Admin account
            const string adminEmail = "admin@labvault.local";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Seed sample EquipmentItems if empty
            if (!await context.EquipmentItems.AnyAsync())
            {
                context.EquipmentItems.AddRange(
                    new EquipmentItem
                    {
                        Name = "Oscilloscope DS1054Z",
                        Category = "Electronics",
                        SerialNumber = "LV-EL-1001",
                        Quantity = 4,
                        Condition = "Good",
                        IsAvailable = true
                    },
                    new EquipmentItem
                    {
                        Name = "Arduino Mega 2560 Kit",
                        Category = "Microcontrollers",
                        SerialNumber = "LV-MC-2045",
                        Quantity = 12,
                        Condition = "New",
                        IsAvailable = true
                    },
                    new EquipmentItem
                    {
                        Name = "3D Printer Prusa i3",
                        Category = "Fabrication",
                        SerialNumber = "LV-FB-3012",
                        Quantity = 2,
                        Condition = "Maintenance",
                        IsAvailable = false
                    },
                    new EquipmentItem
                    {
                        Name = "Digital Multimeter Fluke 117",
                        Category = "Electronics",
                        SerialNumber = "LV-EL-1088",
                        Quantity = 8,
                        Condition = "Good",
                        IsAvailable = true
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
