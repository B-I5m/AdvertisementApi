namespace AdvertisementWebApi.DTOs;

public class UpdateAdvertisementDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public int CategoryId { get; set; }
    public int UserId { get; set; }
}