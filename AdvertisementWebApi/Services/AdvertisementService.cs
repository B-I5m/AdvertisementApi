using AdvertisementWebApi.Data;
using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Entities;
using AdvertisementWebApi.Interfaces;
using AdvertisementWebApi.Responses;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AdvertisementWebApi.Services;

public class AdvertisementService : IAdvertisementService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public AdvertisementService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Response<Advertisement>> CreateAsync(CreateAdvertisementDTO dto)
    {
        var ad = _mapper.Map<Advertisement>(dto);
        _context.Advertisements.Add(ad);
        await _context.SaveChangesAsync();
        return new Response<Advertisement>(ad);
    }

    public async Task<Response<Advertisement>> UpdateAsync(UpdateAdvertisementDTO dto)
    {
        var ad = await _context.Advertisements.FindAsync(dto.Id);
        if (ad == null)
            return new Response<Advertisement>(HttpStatusCode.NotFound, "Advertisement not found");

        _mapper.Map(dto, ad);
        _context.Advertisements.Update(ad);
        await _context.SaveChangesAsync();
        return new Response<Advertisement>(ad);
    }

    public async Task DeleteAsync(int id)
    {
        var ad = await _context.Advertisements.FindAsync(id);
        if (ad != null)
        {
            _context.Advertisements.Remove(ad);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Response<IEnumerable<Advertisement>>> GetAsync()
    {
        var ads = await _context.Advertisements.Include(a => a.Category).ToListAsync();
        return new Response<IEnumerable<Advertisement>>(ads);
    }
}