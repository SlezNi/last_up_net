using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace ProjectNamespace.Data
{
    public static class RoleSeeder
    {
        private static readonly string[] Roles = new[] { "Admin", "Manager", "User" };

        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
