using AdvertisementWebApi.Data;
using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Entities;
using AdvertisementWebApi.Interfaces;
using AdvertisementWebApi.Responses;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace AdvertisementWebApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CategoryService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Response<Category>> CreateAsync(CreateCategoryDTO dto)
    {
        var category = _mapper.Map<Category>(dto);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return new Response<Category>(category);
    }

    public async Task<Response<Category>> UpdateAsync(UpdateCategoryDTO dto)
    {
        var category = await _context.Categories.FindAsync(dto.Id);
        if (category == null)
            return new Response<Category>(System.Net.HttpStatusCode.NotFound, "Category not found");

        _mapper.Map(dto, category);
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
        return new Response<Category>(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Response<IEnumerable<Category>>> GetAsync()
    {
        var categories = await _context.Categories.ToListAsync();
        return new Response<IEnumerable<Category>>(categories);
    }
}