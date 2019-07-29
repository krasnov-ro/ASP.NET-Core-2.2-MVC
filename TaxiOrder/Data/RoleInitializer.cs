using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaxiOrder.Models;

namespace TaxiOrder.Data
{
    public class RoleInitializer
    {
        public static async Task InitializeAsync(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            const string adminUserName = "v-tuktanov@asoft.local";
            const string AdminRoleName = "Admin";
            const string ModeratorRoleName = "Moderator";
            const string UserRoleName = "User";

            if (await roleManager.FindByNameAsync(AdminRoleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(AdminRoleName));
            }
            if (await roleManager.FindByNameAsync(ModeratorRoleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(ModeratorRoleName));
            }

            if (await roleManager.FindByNameAsync(UserRoleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(UserRoleName));
            }

            if (await userManager.FindByNameAsync(adminUserName) == null)
            {
                User admin = new User { UserName = adminUserName };
                IdentityResult result = await userManager.CreateAsync(admin);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, AdminRoleName);
                }
            }
        }
    }
}
