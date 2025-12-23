using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AdvertisementWebApi.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var response = await _accountService.Register(dto);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var response = await _accountService.Login(dto);
        return StatusCode(response.StatusCode, response);
    }
}