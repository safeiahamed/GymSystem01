using GymSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            }
            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "admin@gmail.com",
                    PhoneNumber = "01000000000"
                };
                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if(result.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gmail.com",
                    PhoneNumber = "01100000000"
                };
                result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");

                var user = new ApplicationUser()
                {
                    FirstName = "Safeia",
                    LastName = "Hamed",
                    UserName = "SafeiaHamed",
                    Email = "safeiahamed508@gmail.com",
                    PhoneNumber = "01020012145"
                };
                result = await userManager.CreateAsync(user, "P@ssw0rd");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");
            }
        }
    }
}
