using Microsoft.AspNetCore.Identity;
using nguyenbaokhanh_4601_buoi6.Models;

namespace nguyenbaokhanh_4601_buoi6.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var roleName in new[] { RoleNames.Admin, RoleNames.Member })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        if (await userManager.FindByNameAsync("admin") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@qlbanhang.com",
                FullName = "Quản trị viên",
                Address = "Hà Nội",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, RoleNames.Admin);
            }
        }

        if (await userManager.FindByNameAsync("member") == null)
        {
            var member = new ApplicationUser
            {
                UserName = "member",
                Email = "member@qlbanhang.com",
                FullName = "Thành viên",
                Address = "TP. Hồ Chí Minh",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(member, "Member@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(member, RoleNames.Member);
            }
        }
    }
}
