using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Entities;
using AdvertisementWebApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdvertisementWebApi.Controllers;

[ApiController]
[Route("api/advertisements")]
[Authorize]
public class AdvertisementController : ControllerBase
{
    private readonly IAdvertisementService _service;

    public AdvertisementController(IAdvertisementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.GetAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateAdvertisementDTO dto) =>
        Ok(await _service.CreateAsync(dto));

    [Authorize(Roles = "Admin,Moderator")]
    [HttpPut]
    public async Task<IActionResult> Update(UpdateAdvertisementDTO dto) =>
        Ok(await _service.UpdateAsync(dto));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
}