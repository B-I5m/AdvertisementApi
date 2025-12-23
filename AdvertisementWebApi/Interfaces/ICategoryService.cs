using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Entities;
using AdvertisementWebApi.Responses;

namespace AdvertisementWebApi.Interfaces;

public interface ICategoryService
{
    Task<Response<Category>> CreateAsync(CreateCategoryDTO categoryDTO);
    Task<Response<Category>> UpdateAsync(UpdateCategoryDTO categoryDTO);
    Task DeleteAsync(int id);
    Task<Response<IEnumerable<Category>>> GetAsync();
}