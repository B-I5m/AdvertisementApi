using Microsoft.AspNetCore.Identity;

namespace AdvertisementWebApi.Entities;

public class User : IdentityUser<int>
{
    public List<Advertisement> Advertisements { get; set; } = new();
}