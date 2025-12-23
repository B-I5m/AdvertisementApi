using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Entities;

using AdvertisementWebApi.Responses;

namespace AdvertisementWebApi.Interfaces;

public interface IAdvertisementService
{
    Task<Response<Advertisement>> CreateAsync(CreateAdvertisementDTO advertisementDto);
    Task<Response<Advertisement>> UpdateAsync(UpdateAdvertisementDTO advertisementDto);
    Task DeleteAsync(int id);
    Task<Response<IEnumerable<Advertisement>>> GetAsync();
}