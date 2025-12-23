using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Entities;
using AutoMapper;

namespace AdvertisementWebApi.AutoMapper;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<CreateAdvertisementDTO, Advertisement>().ReverseMap();
        CreateMap<UpdateAdvertisementDTO, Advertisement>().ReverseMap();

        CreateMap<CreateCategoryDTO, Category>().ReverseMap();
        CreateMap<UpdateCategoryDTO, Category>().ReverseMap();
    }
}