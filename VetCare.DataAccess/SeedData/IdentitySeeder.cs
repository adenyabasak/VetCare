using Microsoft.AspNetCore.Identity;
using VetCare.Entities.Concrete;

namespace VetCare.DataAccess.SeedData
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            string adminEmail,
            string adminPassword)
        {
            string[] roles =
            {
                "Admin",
                "Veterinarian",
                "Customer"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new AppRole { Name = role });

                    if (!result.Succeeded)
                        throw new InvalidOperationException(
                            string.Join(", ",
                                result.Errors.Select(x => x.Description)));
                }
            }

            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    admin, adminPassword);

                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        string.Join(", ",
                            result.Errors.Select(x => x.Description)));
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var result = await userManager.AddToRoleAsync(
                    admin, "Admin");

                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        string.Join(", ",
                            result.Errors.Select(x => x.Description)));
            }
        }
    }
}