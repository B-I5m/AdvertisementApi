using System.ComponentModel.DataAnnotations;

namespace AdvertisementWebApi.Entities;

public class BaseEntity
{
    [Key]
    public int Id { get; set; }
}