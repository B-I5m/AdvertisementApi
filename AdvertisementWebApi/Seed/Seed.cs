using AdvertisementWebApi.Common;
using AdvertisementWebApi.Data;
using AdvertisementWebApi.Entities;
using Microsoft.AspNetCore.Identity;

namespace AdvertisementWebApi.Seed;

public class Seed
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;

    public Seed(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedRolesAndAdmin()
    {
        var roles = new[] { Roles.Admin, Roles.Moderator, Roles.User };
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole<int>(role));
        }

        var admin = await _userManager.FindByNameAsync("admin");
        if (admin == null)
        {
            admin = new User
            {
                UserName = "admin",
                Email = "admin@gmail.com",
                PhoneNumber = "1234567890"
            };
            await _userManager.CreateAsync(admin, "Admin123!");
            await _userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}