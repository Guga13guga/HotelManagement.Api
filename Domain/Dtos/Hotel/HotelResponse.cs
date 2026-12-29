using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Api.Domain.Dtos.Hotel;

public class HotelResponse
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
    public required string Name { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    [Range(1, 5)]
    public int Stars { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }
}
