using instapay.model;
using Microsoft.AspNetCore.Identity;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(
        UserManager<AppUser> userManager,
        IConfiguration configuration)
    {
        var adminEmail = configuration["AdminSeed:Email"]!;
        var adminPassword = configuration["AdminSeed:Password"]!;
        var adminFullName = configuration["AdminSeed:FullName"]!;

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin != null)
            return; // الأدمن موجود بالفعل، متعملش حاجة

        var admin = new AppUser
        {
            Email = adminEmail,
            UserName = adminEmail,
            EmailConfirmed = true
        };
        admin.SetFullName(adminFullName);

        var result = await userManager.CreateAsync(admin, adminPassword);

        if (result.Succeeded)
            await userManager.AddToRoleAsync(admin, "Admin");
    }
}