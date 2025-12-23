namespace AdvertisementWebApi.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<Advertisement> Advertisements { get; set; } = new();
}