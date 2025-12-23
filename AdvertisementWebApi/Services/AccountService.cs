using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AdvertisementWebApi.Common;
using AdvertisementWebApi.Data;
using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Entities;
using AdvertisementWebApi.Interfaces;
using AdvertisementWebApi.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace AdvertisementWebApi.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public AccountService(UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager,
        IConfiguration configuration, IEmailService emailService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _emailService = emailService;
    }

    public async Task<Response<RegisterDto>> Register(RegisterDto model)
    {
        var user = new User
        {
            UserName = model.Username,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return new Response<RegisterDto>(System.Net.HttpStatusCode.BadRequest, "Registration failed");

        await _userManager.AddToRoleAsync(user, Roles.User);
        return new Response<RegisterDto>(model);
    }

    public async Task<Response<string>> Login(LoginDto login)
    {
        var user = await _userManager.FindByNameAsync(login.Username);
        if (user == null || !await _userManager.CheckPasswordAsync(user, login.Password))
            return new Response<string>(System.Net.HttpStatusCode.BadRequest, "Login failed");

        var token = await GenerateJwtToken(user);
        return new Response<string>(token);
    }

    private async Task<string> GenerateJwtToken(User user)
    {
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!)
        };
        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256)
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public Task<Response<string>> AddOrRemoveUserFromRole(UserRoleDto userRole, bool delete = false)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> ResetPassword(ResetPasswordDto resetPasswordDto)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> ForgotPasswordTokenGenerator(ForgotPasswordDto forgotPasswordDto)
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> ChangePassword(ChangePasswordDto passwordDto, string userId)
    {
        throw new NotImplementedException();
    }
}
